using TMPro;
using UnityEngine;

namespace _Game.Scripts.UI {
    public class DiscrepancyCheckResult : MonoBehaviour {
        [SerializeField] private TextMeshProUGUI _text;
        [SerializeField] private Color _discrepancyColor = new(1f, 0.45f, 0.4f, 1f);
        [SerializeField] private Color _noDiscrepancyColor = new(0.6f, 0.92f, 0.6f, 1f);

        public void Show(string text, bool discrepancyFound) {
            _text.text = text;
            _text.color = discrepancyFound ? _discrepancyColor : _noDiscrepancyColor;
            gameObject.SetActive(true);
        }

        public void Hide() {
            gameObject.SetActive(false);
        }
    }
}
