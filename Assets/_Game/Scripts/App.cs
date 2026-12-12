using UnityEngine;

namespace _Game.Scripts {
    public class App : MonoBehaviour {
        [SerializeField] private GameCameraController _gameCamera;
        [SerializeField] private Table _table;

        private void Start() {
            _gameCamera.FollowTable(_table);
        }
    }
}