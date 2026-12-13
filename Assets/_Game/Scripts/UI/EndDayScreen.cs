using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace _Game.Scripts.UI {
    public class EndDayScreen : MonoBehaviour {
        [SerializeField] private TextMeshProUGUI _titleText;
        [SerializeField] private TextMeshProUGUI _scoreText;
        [SerializeField] private TextMeshProUGUI _resultText;
        [SerializeField] private Button _restartButton;
        [SerializeField] private TextMeshProUGUI _buttonText;
        [SerializeField] private string _titleFormat = "День {0} окончен";
        [SerializeField] private string _successText = "Цель дня выполнена";
        [SerializeField] private string _failText = "Цель дня не выполнена";
        [SerializeField] private string _gameCompletedText = "Все дни пройдены!";
        [SerializeField] private string _nextDayButtonText = "Следующий день";
        [SerializeField] private string _startOverButtonText = "Начать с первого дня";
        [SerializeField] private Color _successColor = new(0.6f, 0.92f, 0.6f, 1f);
        [SerializeField] private Color _failColor = new(1f, 0.45f, 0.4f, 1f);

        private bool _goToNextDay;

        public void Show(int dayNumber, bool hasNextDay, int score, int targetScore, int correct, int wrong) {
            _titleText.text = string.Format(_titleFormat, dayNumber);
            _scoreText.text = $"Очки: {score} / {targetScore}\nВерно: {correct}    Ошибок: {wrong}";

            var success = score >= targetScore;
            _resultText.text = success ? hasNextDay ? _successText : _gameCompletedText : _failText;
            _resultText.color = success ? _successColor : _failColor;

            _goToNextDay = success && hasNextDay;
            _buttonText.text = _goToNextDay ? _nextDayButtonText : _startOverButtonText;

            gameObject.SetActive(true);
        }

        private void Awake() {
            _restartButton.onClick.AddListener(OnButtonClicked);
        }

        private void OnButtonClicked() {
            if (_goToNextDay) {
                GameProgress.NextDay();
            } else {
                GameProgress.StartOver();
            }

            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}
