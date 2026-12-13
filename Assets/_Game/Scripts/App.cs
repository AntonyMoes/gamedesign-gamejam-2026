using _Game.Scripts.Data;
using _Game.Scripts.Objects;
using UnityEngine;

namespace _Game.Scripts {
    public class App : MonoBehaviour {
        [SerializeField] private GameCameraController _gameCamera;
        [SerializeField] private Table _table;
        [SerializeField] private LevelController _levelController;
        [SerializeField] private GameSettings _gameSettings;

        private void Start() {
            _gameCamera.FollowTable(_table);

            if (GameProgress.DayIndex >= _gameSettings.Levels.Length) {
                GameProgress.StartOver();
            }

            _levelController.StartLevel(_gameSettings, _gameSettings.Levels[GameProgress.DayIndex]);
        }
    }
}
