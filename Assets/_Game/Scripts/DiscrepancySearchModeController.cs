using System;
using System.Collections.Generic;
using System.Linq;
using _Game.Scripts.Checks;
using _Game.Scripts.Drag;
using _Game.Scripts.UI;
using GeneralUtils;
using UnityEngine;
using Event = GeneralUtils.Event;

namespace _Game.Scripts {
    [DefaultExecutionOrder(150)]
    public class DiscrepancySearchModeController : MonoBehaviour {
        private const int MouseButton = 0;
        private const int MaxSelected = 2;

        [SerializeField] private DiscrepancyModeHider _hider;
        [SerializeField] private DiscrepancyCheckView _checkView;
        [SerializeField] private TableDragController _dragController;
        [SerializeField] private bool _allowDeselection = true;
        [SerializeField] private string _noDiscrepancyText = "Несоответствий не найдено";

        private readonly Event<Discrepancy> _discrepancyFoundEvent = new();
        public IEvent<Discrepancy> DiscrepancyFoundEvent => _discrepancyFoundEvent;

        private readonly Event _selectionChangedEvent = new();
        public IEvent SelectionChangedEvent => _selectionChangedEvent;

        private readonly List<CheckableThing> _selection = new();

        private CheckableRule[] _rules = Array.Empty<CheckableRule>();
        private bool _modeActive;

        public bool ModeActive => _modeActive;
        public IReadOnlyList<CheckableThing> Selection => _selection;

        public void ToggleMode() {
            SetModeActive(!_modeActive);
        }

        public void SetModeActive(bool active) {
            _modeActive = active;
            _dragController.enabled = !active;
            _checkView.Hide();
            ClearSelection();
            _hider.SetActive(active);
        }

        public void SetRules(CheckableRule[] rules) {
            _rules = rules;
        }

        public void ClearSelection() {
            _selection.Clear();
            OnSelectionChanged();
        }

        private void LateUpdate() {
            if (!_modeActive || !Input.GetMouseButtonDown(MouseButton)) {
                return;
            }

            if (_selection.Count == MaxSelected || ScreenUIPointer.IsOverScreenUI()) {
                return;
            }

            var thing = FindUncoveredThingAt(_dragController.MouseWorldPoint);
            if (thing == null) {
                if (_allowDeselection && _selection.Count > 0) {
                    ClearSelection();
                }

                return;
            }

            TrySelect(thing);
        }

        private CheckableThing FindUncoveredThingAt(Vector2 point) {
            if (!_dragController.TryGetTopmostAt(point, out var topmost)) {
                return FindStaticThingAt(point);
            }

            CheckableThing best = null;
            var bestArea = float.MaxValue;
            foreach (var thing in topmost.GetComponentsInChildren<CheckableThing>()) {
                if (thing.GetComponentInParent<Draggable>() != topmost) {
                    continue;
                }

                var thingCollider = thing.Collider;
                if (thingCollider == null || !thingCollider.enabled || !thingCollider.OverlapPoint(point)) {
                    continue;
                }

                var size = thingCollider.bounds.size;
                var area = size.x * size.y;
                if (area < bestArea) {
                    best = thing;
                    bestArea = area;
                }
            }

            return best;
        }

        private static CheckableThing FindStaticThingAt(Vector2 point) {
            CheckableThing best = null;
            var bestArea = float.MaxValue;
            foreach (var hit in Physics2D.OverlapPointAll(point)) {
                if (!hit.TryGetComponent<CheckableThing>(out var thing) || thing.Collider != hit) {
                    continue;
                }

                if (thing.GetComponentInParent<Draggable>() != null) {
                    continue;
                }

                var size = hit.bounds.size;
                var area = size.x * size.y;
                if (area < bestArea) {
                    best = thing;
                    bestArea = area;
                }
            }

            return best;
        }

        private void TrySelect(CheckableThing thing) {
            if (_selection.Contains(thing)) {
                if (!_allowDeselection) {
                    return;
                }

                _selection.Remove(thing);
                OnSelectionChanged();
                return;
            }

            if (thing is CheckableRule && _selection.Any(selected => selected is CheckableRule)) {
                if (!_allowDeselection) {
                    return;
                }

                _selection.RemoveAll(selected => selected is CheckableRule);
            }

            _selection.Add(thing);
            OnSelectionChanged();

            if (_selection.Count == MaxSelected) {
                StartCheck(_selection[0], _selection[1]);
            }
        }

        private void StartCheck(CheckableThing thing1, CheckableThing thing2) {
            var discrepancy = GetDiscrepancy(thing1, thing2);
            var resultText = discrepancy != null ? discrepancy.Text : _noDiscrepancyText;
            _checkView.Play(thing1, thing2, resultText, discrepancy != null, () => OnCheckFinished(discrepancy));
        }

        private void OnCheckFinished(Discrepancy discrepancy) {
            SetModeActive(false);
            if (discrepancy != null) {
                _discrepancyFoundEvent.Invoke(discrepancy);
            }
        }

        private Discrepancy GetDiscrepancy(CheckableThing thing1, CheckableThing thing2) {
            var rule = thing1 as CheckableRule ?? thing2 as CheckableRule;
            if (rule != null) {
                var property = thing1 as CheckableProperty ?? thing2 as CheckableProperty;
                return rule.FindDiscrepancy(property);
            }

            var prop1 = (CheckableProperty) thing1;
            var prop2 = (CheckableProperty) thing2;
            foreach (var possibleRule in _rules) {
                var discrepancy = possibleRule.FindDiscrepancy(prop1, prop2);
                if (discrepancy != null) {
                    return discrepancy;
                }
            }

            return null;
        }

        private void OnSelectionChanged() {
            _hider.SetHighlighted(_selection);
            _selectionChangedEvent.Invoke();
        }
    }
}
