using _Game.Scripts.Objects;
using UnityEngine;

namespace _Game.Scripts {
    public class GameCameraController : MonoBehaviour {
        [SerializeField] private Camera _camera;
        [SerializeField, Range(0.1f, 1f)] private float _maxVerticalTableSpace = 0.5f;

        private Table _table;

        public Camera Camera => _camera;

        public void FollowTable(Table table) {
            _table = table;
            FitToTable();
        }

        private void LateUpdate() {
            if (_table == null) {
                return;
            }

            FitToTable();
        }

        private void FitToTable() {
            var minVerticalCameraSize = _table.Size.y / _maxVerticalTableSpace / 2f;
            var targetHorizontalCameraSize = _table.Size.x / _camera.aspect / 2f;

            _camera.orthographicSize = Mathf.Max(minVerticalCameraSize, targetHorizontalCameraSize);

            var tableBottom = _table.Position.y - _table.Size.y / 2f;
            _camera.transform.position = new Vector3(_table.Position.x, tableBottom + _camera.orthographicSize,
                _camera.transform.position.z);
        }
    }
}