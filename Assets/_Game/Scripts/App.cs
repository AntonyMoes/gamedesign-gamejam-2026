using System;
using _Game.Scripts.Data;
using _Game.Scripts.Objects;
using _Game.Scripts.UI;
using UnityEngine;

namespace _Game.Scripts {
    public class App : MonoBehaviour {
        [SerializeField] private GameCameraController _gameCamera;
        [SerializeField] private Table _table;
        [SerializeField] private LevelController _levelController;
        [SerializeField] private GameSettings _gameSettings;
        [SerializeField] private MainMenu _mainMenu;
        [SerializeField] private string _backgroundTrack = "Фон вар1";
        [SerializeField] private float _backgroundVolume = 0.3f;

        private IDisposable _playSubscription;

        private void Start() {
            _gameCamera.FollowTable(_table);
            AudioController.Instance.Play(_backgroundTrack, _backgroundVolume, true);

            if (GameProgress.GameStarted) {
                _mainMenu.HideImmediately();
                StartCurrentLevel();
                return;
            }

            _playSubscription = _mainMenu.PlayClickedEvent.Subscribe(OnPlayClicked);
            _mainMenu.Show();
        }

        private void OnDestroy() {
            _playSubscription?.Dispose();
        }

        private void OnPlayClicked() {
            _playSubscription?.Dispose();
            _playSubscription = null;

            GameProgress.StartOver();
            GameProgress.MarkGameStarted();
            _mainMenu.Hide();
            StartCurrentLevel();
        }

        private void StartCurrentLevel() {
            if (GameProgress.DayIndex >= _gameSettings.Levels.Length) {
                GameProgress.StartOver();
            }

            _levelController.StartLevel(_gameSettings, _gameSettings.Levels[GameProgress.DayIndex]);
        }
    }
}
