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
        private const string LogTag = "[DiscrepancySearch]";

        [SerializeField] private DiscrepancyModeHider _hider;
        [SerializeField] private TableDragController _dragController;
        [SerializeField] private bool _allowDeselection = true;

        private readonly Event _discrepancyFoundEvent = new();
        public IEvent DiscrepancyFoundEvent => _discrepancyFoundEvent;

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
            Debug.Log($"{LogTag} SetModeActive({active})", this);

            _modeActive = active;
            _dragController.enabled = !active;
            ClearSelection();
            _hider.SetActive(active);
        }

        public void SetRules(CheckableRule[] rules) {
            _rules = rules;
            Debug.Log($"{LogTag} SetRules: {rules.Length} [{DescribeThings(rules)}]", this);
        }

        public void ClearSelection() {
            _selection.Clear();
            OnSelectionChanged();
        }

        private void LateUpdate() {
            if (!_modeActive || !Input.GetMouseButtonDown(MouseButton)) {
                return;
            }

            if (_selection.Count == MaxSelected) {
                Debug.Log($"{LogTag} Click ignored: {MaxSelected} things are already selected.", this);
                return;
            }

            if (ScreenUIPointer.IsOverScreenUI()) {
                Debug.Log($"{LogTag} Click ignored: pointer is over screen UI.", this);
                return;
            }

            var point = _dragController.MouseWorldPoint;
            var thing = FindUncoveredThingAt(point);
            if (thing == null) {
                if (_allowDeselection && _selection.Count > 0) {
                    Debug.Log($"{LogTag} Click at {point}: nothing selectable, clearing selection.", this);
                    ClearSelection();
                } else {
                    Debug.Log($"{LogTag} Click at {point}: nothing selectable.", this);
                }

                return;
            }

            Debug.Log($"{LogTag} Click at {point}: picked {Describe(thing)}.", thing);
            TrySelect(thing);
        }

        private CheckableThing FindUncoveredThingAt(Vector2 point) {
            if (!_dragController.TryGetTopmostAt(point, out var topmost)) {
                Debug.Log($"{LogTag} No draggable under {point}, checking static things.", this);
                return FindStaticThingAt(point);
            }

            Debug.Log($"{LogTag} Topmost draggable at {point}: '{topmost.name}'.", topmost);

            CheckableThing best = null;
            var bestArea = float.MaxValue;
            foreach (var thing in topmost.GetComponentsInChildren<CheckableThing>()) {
                if (thing.GetComponentInParent<Draggable>() != topmost) {
                    continue;
                }

                var thingCollider = thing.Collider;
                if (thingCollider == null) {
                    Debug.LogWarning($"{LogTag} {Describe(thing)} has no collider assigned.", thing);
                    continue;
                }

                if (!thingCollider.enabled || !thingCollider.OverlapPoint(point)) {
                    continue;
                }

                Debug.Log($"{LogTag} {Describe(thing)} is under the pointer, collider bounds {thingCollider.bounds}.",
                    thing);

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
                    Debug.Log($"{LogTag} {Describe(thing)} is already selected and deselection is disabled.", thing);
                    return;
                }

                _selection.Remove(thing);
                OnSelectionChanged();
                return;
            }

            if (thing is CheckableRule && _selection.Any(selected => selected is CheckableRule)) {
                if (!_allowDeselection) {
                    Debug.Log($"{LogTag} {Describe(thing)} ignored: a rule is already selected and deselection " +
                              "is disabled.", thing);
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
            Debug.Log($"{LogTag} StartCheck: {Describe(thing1)} and {Describe(thing2)}.", this);

            var discrepancy = GetDiscrepancy(thing1, thing2);
            Debug.LogError($"{LogTag} DISCREPANCY: {discrepancy?.Text}", this);
            // TODO start check animation
            // TODO show result, close mode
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
            Debug.Log($"{LogTag} Selection: [{DescribeThings(_selection)}]", this);

            _hider.SetHighlighted(_selection);
            _selectionChangedEvent.Invoke();
        }

        private static string Describe(CheckableThing thing) {
            var owner = thing.GetComponentInParent<Draggable>();
            return $"{thing.GetType().Name} '{thing.name}' on '{(owner != null ? owner.name : "<no draggable>")}'";
        }

        private static string DescribeThings(IEnumerable<CheckableThing> things) {
            return string.Join(", ", things.Select(thing => thing != null ? Describe(thing) : "<destroyed>"));
        }
    }
}
