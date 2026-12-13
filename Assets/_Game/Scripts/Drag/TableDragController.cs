using System.Collections.Generic;
using _Game.Scripts.Objects;
using _Game.Scripts.UI;
using GeneralUtils;
using UnityEngine;

namespace _Game.Scripts.Drag {
    [DefaultExecutionOrder(100)]
    public class TableDragController : MonoBehaviour {
        private const int MouseButton = 0;
        
        [SerializeField] private GameCameraController _gameCamera;
        [SerializeField] private Table _table;
        [SerializeField] private float _minZ = 1f;
        [SerializeField] private float _zIncrement = 0.1f;

        private readonly List<Draggable> _objects = new();

        private readonly Event<Draggable> _droppedEvent = new();
        public IEvent<Draggable> DroppedEvent => _droppedEvent;

        private Draggable _dragged;
        private Vector2 _grabOffset;
        private Vector2 _boundsMinOffset;
        private Vector2 _boundsMaxOffset;

        public Vector2 MouseWorldPoint => _gameCamera.Camera.ScreenToWorldPoint(Input.mousePosition);

        public bool TryGetTopmostAt(Vector2 point, out Draggable draggable) {
            Physics2D.SyncTransforms();

            for (var i = _objects.Count - 1; i >= 0; i--) {
                var candidate = _objects[i];
                if (candidate != null && candidate.isActiveAndEnabled && ContainsPoint(candidate.Collider, point)) {
                    draggable = candidate;
                    return true;
                }
            }

            draggable = null;
            return false;
        }

        public void Register(Draggable draggable) {
            if (!_objects.Contains(draggable)) {
                _objects.Add(draggable);
            }

            Reorder();
        }

        public void Unregister(Draggable draggable) {
            if (draggable == _dragged) {
                EndDrag();
            }

            _objects.Remove(draggable);

            Reorder();
        }

        private void LateUpdate() {
            if (_dragged != null && !_dragged.isActiveAndEnabled) {
                EndDrag();
            }

            if (_dragged != null) {
                if (Input.GetMouseButton(MouseButton)) {
                    MoveDragged();
                } else {
                    var dropped = _dragged;
                    EndDrag();
                    Physics2D.SyncTransforms();
                    _droppedEvent.Invoke(dropped);
                }

                return;
            }

            _dragged = null;

            if (Input.GetMouseButtonDown(MouseButton)) {
                TryStartDrag();
            }
        }

        private void OnDisable() {
            EndDrag();
        }

        private void TryStartDrag() {
            if (ScreenUIPointer.IsOverScreenUI()) {
                return;
            }

            var point = MouseWorldPoint;
            if (TryGetTopmostAt(point, out var draggable)) {
                StartDrag(draggable, point);
            }
        }

        private void StartDrag(Draggable draggable, Vector2 grabPoint) {
            _dragged = draggable;

            var position = (Vector2) draggable.transform.position;
            var bounds = draggable.Collider.bounds;
            _grabOffset = position - grabPoint;
            _boundsMinOffset = (Vector2) bounds.min - position;
            _boundsMaxOffset = (Vector2) bounds.max - position;

            _objects.Remove(draggable);
            _objects.Add(draggable);
            Reorder();

            MoveDragged();
        }

        private void MoveDragged() {
            var target = ClampToTable(MouseWorldPoint + _grabOffset);
            var draggedTransform = _dragged.transform;
            draggedTransform.position = new Vector3(target.x, target.y, draggedTransform.position.z);
        }

        private void EndDrag() {
            _dragged = null;
        }

        private Vector2 ClampToTable(Vector2 position) {
            if (_table == null) {
                return position;
            }

            var rect = _table.Rect;
            return new Vector2(
                ClampAxis(position.x, rect.xMin - _boundsMinOffset.x, rect.xMax - _boundsMaxOffset.x),
                ClampAxis(position.y, rect.yMin - _boundsMinOffset.y, rect.yMax - _boundsMaxOffset.y)
            );
        }

        private static float ClampAxis(float value, float min, float max) {
            return min <= max ? Mathf.Clamp(value, min, max) : (min + max) / 2f;
        }

        private static bool ContainsPoint(Collider2D @collider, Vector2 point) {
            return @collider.enabled && @collider.OverlapPoint(point);
        }

        private void Reorder() {
            _objects.RemoveAll(draggable => draggable == null);

            var surfaceZ = _table != null ? _table.Position.z : 0f;
            for (var i = 0; i < _objects.Count; i++) {
                var objectTransform = _objects[i].transform;
                var z = surfaceZ - (_minZ + i * _zIncrement);
                objectTransform.position = objectTransform.position.With(z: z);
            }
        }
    }
}
