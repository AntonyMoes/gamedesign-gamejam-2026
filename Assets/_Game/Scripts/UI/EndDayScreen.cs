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
        [SerializeField] private string _titleFormat = "{0} окончен";
        [SerializeField] private string _successText = "Цель дня выполнена";
        [SerializeField] private string _failText = "Цель дня не выполнена";
        [SerializeField] private string _gameCompletedText = "Все дни пройдены!";
        [SerializeField] private string _nextDayButtonText = "Следующий день";
        [SerializeField] private string _startOverButtonText = "Начать с первого дня";
        [SerializeField] private Color _successColor = new(0.6f, 0.92f, 0.6f, 1f);
        [SerializeField] private Color _failColor = new(1f, 0.45f, 0.4f, 1f);

        [SerializeField] private string _winTrack = "выигрыш";
        [SerializeField] private string _loseTrack = "проигрыш";
        [SerializeField] private float _resultVolume = 0.6f;

        private bool _goToNextDay;

        public void Show(Result result) {
            _titleText.text = string.Format(_titleFormat, result.LevelName);
            var grade = result.Correct - result.Wrong;
            _scoreText.text = $"Верно: {result.Correct}    Ошибок: {result.Wrong}    Итог: {grade} / {result.TargetGrade}\n" +
                              $"За решения: {result.DecisionPoints}\n" +
                              $"За оставшееся время ({result.SecondsLeft} с): {result.TimePoints}\n" +
                              $"Очки за день: {result.DayPoints}\n" +
                              $"Всего очков: {result.TotalPoints}";

            var success = grade >= result.TargetGrade;
            _resultText.text = success ? result.HasNextDay ? _successText : _gameCompletedText : _failText;
            _resultText.color = success ? _successColor : _failColor;

            _goToNextDay = success && result.HasNextDay;
            _buttonText.text = _goToNextDay ? _nextDayButtonText : _startOverButtonText;

            gameObject.SetActive(true);
            AudioController.Instance.Play(success ? _winTrack : _loseTrack, _resultVolume);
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

        public struct Result {
            public string LevelName;
            public bool HasNextDay;
            public int Correct;
            public int Wrong;
            public int DecisionPoints;
            public int SecondsLeft;
            public int TimePoints;
            public int DayPoints;
            public int TargetGrade;
            public int TotalPoints;
        }
    }
}
