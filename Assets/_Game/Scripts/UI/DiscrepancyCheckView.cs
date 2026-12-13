using System;
using System.Collections;
using _Game.Scripts.Checks;
using UnityEngine;

namespace _Game.Scripts.UI {
    [RequireComponent(typeof(RectTransform))]
    public class DiscrepancyCheckView : MonoBehaviour {
        [SerializeField] private GameCameraController _gameCamera;
        [SerializeField] private RectTransform _line;
        [SerializeField] private DiscrepancyCheckResult _result;
        [SerializeField] private float _lineWidth = 6f;
        [SerializeField] private float _linePadding = 12f;
        [SerializeField] private float _lineDuration = 0.6f;
        [SerializeField] private float _resultDelay = 0.15f;
        [SerializeField] private float _resultDuration = 1f;

        private Coroutine _playing;

        private RectTransform RectTransform => (RectTransform) transform;

        public void Play(CheckableThing from, CheckableThing to, string resultText, bool discrepancyFound,
            Action onFinished) {
            Hide();
            _playing = StartCoroutine(PlayRoutine(from, to, resultText, discrepancyFound, onFinished));
        }

        public void Hide() {
            if (_playing != null) {
                StopCoroutine(_playing);
                _playing = null;
            }

            _line.gameObject.SetActive(false);
            _result.Hide();
        }

        private IEnumerator PlayRoutine(CheckableThing from, CheckableThing to, string resultText,
            bool discrepancyFound, Action onFinished) {
            GetLineEnds(from, to, out var start, out var end);
            var delta = end - start;
            var length = delta.magnitude;

            _line.anchoredPosition = start;
            _line.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg);
            _line.sizeDelta = new Vector2(0f, _lineWidth);
            _line.gameObject.SetActive(true);

            for (var time = 0f; time < _lineDuration; time += Time.deltaTime) {
                var progress = Mathf.SmoothStep(0f, 1f, time / _lineDuration);
                _line.sizeDelta = new Vector2(length * progress, _lineWidth);
                yield return null;
            }

            _line.sizeDelta = new Vector2(length, _lineWidth);

            yield return new WaitForSeconds(_resultDelay);

            _result.Show(resultText, discrepancyFound);

            yield return new WaitForSeconds(_resultDuration);

            _playing = null;
            _line.gameObject.SetActive(false);
            _result.Hide();
            onFinished?.Invoke();
        }

        private void GetLineEnds(CheckableThing from, CheckableThing to, out Vector2 start, out Vector2 end) {
            var fromRect = GetLocalRect(from);
            var toRect = GetLocalRect(to);
            var delta = toRect.center - fromRect.center;

            var fromExit = GetExitFraction(fromRect, delta);
            var toExit = GetExitFraction(toRect, delta);
            if (fromExit + toExit >= 1f) {
                start = fromRect.center;
                end = toRect.center;
                return;
            }

            start = fromRect.center + delta * fromExit;
            end = toRect.center - delta * toExit;
        }

        private static float GetExitFraction(Rect rect, Vector2 delta) {
            var x = Mathf.Abs(delta.x) > Mathf.Epsilon ? rect.width / 2f / Mathf.Abs(delta.x) : float.MaxValue;
            var y = Mathf.Abs(delta.y) > Mathf.Epsilon ? rect.height / 2f / Mathf.Abs(delta.y) : float.MaxValue;
            return Mathf.Min(x, y);
        }

        private Rect GetLocalRect(CheckableThing thing) {
            var bounds = thing.Collider.bounds;
            var min = WorldToLocal(bounds.min);
            var max = WorldToLocal(bounds.max);
            var rect = Rect.MinMaxRect(Mathf.Min(min.x, max.x), Mathf.Min(min.y, max.y), Mathf.Max(min.x, max.x),
                Mathf.Max(min.y, max.y));
            rect.min -= Vector2.one * _linePadding;
            rect.max += Vector2.one * _linePadding;
            return rect;
        }

        private Vector2 WorldToLocal(Vector3 worldPoint) {
            var canvas = GetComponentInParent<Canvas>().rootCanvas;
            var uiCamera = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
            var screenPoint = _gameCamera.Camera.WorldToScreenPoint(worldPoint);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(RectTransform, screenPoint, uiCamera,
                out var localPoint);
            return localPoint - RectTransform.rect.center;
        }
    }
}
