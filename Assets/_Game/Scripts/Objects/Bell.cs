using _Game.Scripts.Drag;
using _Game.Scripts.UI;
using DG.Tweening;
using GeneralUtils;
using UnityEngine;
using Event = GeneralUtils.Event;

namespace _Game.Scripts.Objects {
    public class Bell : MonoBehaviour {
        private const int MouseButton = 0;

        [SerializeField] private Collider2D _collider;
        [SerializeField] private TableDragController _dragController;
        [SerializeField] private float _punchScale = 0.15f;
        [SerializeField] private float _punchDuration = 0.3f;
        [SerializeField] private string _ringTrack = "Колокольчик";
        [SerializeField] private float _ringVolume = 0.6f;

        private readonly Event _rungEvent = new();
        public IEvent RungEvent => _rungEvent;

        private Vector3 _baseScale;

        private void Awake() {
            _baseScale = transform.localScale;
        }

        private void Update() {
            if (!Input.GetMouseButtonDown(MouseButton) || !_dragController.isActiveAndEnabled) {
                return;
            }

            if (ScreenUIPointer.IsOverScreenUI()) {
                return;
            }

            var point = _dragController.MouseWorldPoint;
            if (!_collider.OverlapPoint(point) || _dragController.TryGetTopmostAt(point, out _)) {
                return;
            }

            transform.DOKill(true);
            transform.DOPunchScale(_baseScale * _punchScale, _punchDuration).SetLink(gameObject);
            AudioController.Instance.Play(_ringTrack, _ringVolume);
            _rungEvent.Invoke();
        }
    }
}
