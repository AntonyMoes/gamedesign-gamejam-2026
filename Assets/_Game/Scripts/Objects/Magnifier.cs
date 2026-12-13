using _Game.Scripts.Drag;
using _Game.Scripts.UI;
using DG.Tweening;
using UnityEngine;

namespace _Game.Scripts.Objects {
    public class Magnifier : MonoBehaviour {
        private const int MouseButton = 0;

        [SerializeField] private Collider2D _collider;
        [SerializeField] private TableDragController _dragController;
        [SerializeField] private DiscrepancySearchModeController _modeController;
        [SerializeField] private float _activeScale = 1.15f;
        [SerializeField] private float _scaleDuration = 0.15f;

        private Vector3 _baseScale;
        private bool _shownActive;

        private void Awake() {
            _baseScale = transform.localScale;
        }

        private void Update() {
            if (Input.GetMouseButtonDown(MouseButton) && IsClicked()) {
                _modeController.ToggleMode();
            }

            if (_shownActive != _modeController.ModeActive) {
                _shownActive = _modeController.ModeActive;
                transform.DOKill();
                transform.DOScale(_shownActive ? _baseScale * _activeScale : _baseScale, _scaleDuration)
                    .SetLink(gameObject);
            }
        }

        private bool IsClicked() {
            if (ScreenUIPointer.IsOverScreenUI()) {
                return false;
            }

            var point = _dragController.MouseWorldPoint;
            if (!_collider.OverlapPoint(point)) {
                return false;
            }

            return _modeController.ModeActive || !_dragController.TryGetTopmostAt(point, out _);
        }
    }
}
