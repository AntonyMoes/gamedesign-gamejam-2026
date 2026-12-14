using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace _Game.Scripts.UI {
    public class TextLinks : MonoBehaviour, IPointerDownHandler, IPointerClickHandler, IPointerEnterHandler,
        IPointerExitHandler {
        [SerializeField] private TextMeshProUGUI _text;
        [SerializeField] private Color _hoverColor = new(1f, 0.65f, 0.3f, 1f);

        private string _originalText;
        private bool _pointerInside;
        private Camera _eventCamera;
        private string _hoveredLink;

#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")]
        private static extern void OpenUrlOnPointerUp(string url);
#endif

        public void OnPointerDown(PointerEventData eventData) {
#if UNITY_WEBGL && !UNITY_EDITOR
            var url = FindLink(eventData.position, eventData.pressEventCamera);
            if (url != null) {
                OpenUrlOnPointerUp(url);
            }
#endif
        }

        public void OnPointerClick(PointerEventData eventData) {
#if !UNITY_WEBGL || UNITY_EDITOR
            var url = FindLink(eventData.position, eventData.pressEventCamera);
            if (url != null) {
                Application.OpenURL(url);
            }
#endif
        }

        public void OnPointerEnter(PointerEventData eventData) {
            _pointerInside = true;
            _eventCamera = eventData.enterEventCamera;
        }

        public void OnPointerExit(PointerEventData eventData) {
            _pointerInside = false;
            SetHoveredLink(null);
        }

        private void Awake() {
            _originalText = _text.text;
        }

        private void OnDisable() {
            _pointerInside = false;
            SetHoveredLink(null);
        }

        private void Update() {
            if (_pointerInside) {
                SetHoveredLink(FindLink(Input.mousePosition, _eventCamera));
            }
        }

        private string FindLink(Vector2 position, Camera eventCamera) {
            var index = TMP_TextUtilities.FindIntersectingLink(_text, position, eventCamera);
            return index < 0 ? null : _text.textInfo.linkInfo[index].GetLinkID();
        }

        private void SetHoveredLink(string link) {
            if (link == _hoveredLink) {
                return;
            }

            _hoveredLink = link;
            if (link == null) {
                _text.text = _originalText;
                return;
            }

            var pattern = $"(<link=\"{Regex.Escape(link)}\">)<color=[^>]*>";
            var replacement = $"$1<color=#{ColorUtility.ToHtmlStringRGB(_hoverColor)}>";
            _text.text = Regex.Replace(_originalText, pattern, replacement);
        }
    }
}
