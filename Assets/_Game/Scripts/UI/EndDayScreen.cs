using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace _Game.Scripts.UI {
    public class EndDayScreen : MonoBehaviour {
        [SerializeField] private TextMeshProUGUI _scoreText;
        [SerializeField] private TextMeshProUGUI _resultText;
        [SerializeField] private Button _restartButton;
        [SerializeField] private string _successText = "Цель дня выполнена";
        [SerializeField] private string _failText = "Цель дня не выполнена";
        [SerializeField] private Color _successColor = new(0.6f, 0.92f, 0.6f, 1f);
        [SerializeField] private Color _failColor = new(1f, 0.45f, 0.4f, 1f);

        public void Show(int score, int targetScore, int correct, int wrong) {
            _scoreText.text = $"Очки: {score} / {targetScore}\nВерно: {correct}    Ошибок: {wrong}";

            var success = score >= targetScore;
            _resultText.text = success ? _successText : _failText;
            _resultText.color = success ? _successColor : _failColor;

            gameObject.SetActive(true);
        }

        private void Awake() {
            _restartButton.onClick.AddListener(Restart);
        }

        private static void Restart() {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}
