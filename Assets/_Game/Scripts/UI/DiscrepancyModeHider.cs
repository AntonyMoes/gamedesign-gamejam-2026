using System.Collections.Generic;
using _Game.Scripts.Checks;
using UnityEngine;
using UnityEngine.UI;

namespace _Game.Scripts.UI {
    [RequireComponent(typeof(Image))]
    [DefaultExecutionOrder(200)]
    public class DiscrepancyModeHider : MonoBehaviour {
        private const int MaxHoles = 8;
        private const string ExpectedShaderName = "_Game/UI/DiscrepancyHider";
        private const string ResourcesMaterialPath = "DiscrepancyHider";
        private static readonly int HolesId = Shader.PropertyToID("_Holes");
        private static readonly int HoleCountId = Shader.PropertyToID("_HoleCount");

        [SerializeField] private GameCameraController _gameCamera;
        [SerializeField] private float _padding = 12f;

        private readonly List<CheckableThing> _highlighted = new();
        private readonly Vector4[] _holes = new Vector4[MaxHoles];

        private Image _image;
        private Material _material;

        public void SetActive(bool active) {
            gameObject.SetActive(active);
        }

        public void SetHighlighted(IEnumerable<CheckableThing> things) {
            _highlighted.Clear();
            _highlighted.AddRange(things);
        }

        private void Awake() {
            _image = GetComponent<Image>();
            _image.raycastTarget = false;
            _material = new Material(GetSourceMaterial());
            _image.material = _material;
        }

        private Material GetSourceMaterial() {
            var imageMaterial = _image.material;
            if (imageMaterial != null && imageMaterial.shader.name == ExpectedShaderName) {
                return imageMaterial;
            }

            var resourcesMaterial = Resources.Load<Material>(ResourcesMaterialPath);
            return resourcesMaterial != null ? resourcesMaterial : imageMaterial;
        }

        private void OnDestroy() {
            if (_material != null) {
                Destroy(_material);
            }
        }

        private void LateUpdate() {
            var canvas = _image.canvas;
            if (canvas == null) {
                return;
            }

            var rootCanvas = canvas.rootCanvas;
            var canvasTransform = (RectTransform) rootCanvas.transform;
            var uiCamera = rootCanvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : rootCanvas.worldCamera;

            var count = 0;
            foreach (var thing in _highlighted) {
                if (count == MaxHoles) {
                    break;
                }

                if (thing == null || thing.Collider == null) {
                    continue;
                }

                var bounds = thing.Collider.bounds;
                var min = WorldToCanvas(bounds.min, canvasTransform, uiCamera);
                var max = WorldToCanvas(bounds.max, canvasTransform, uiCamera);
                _holes[count++] = new Vector4(
                    Mathf.Min(min.x, max.x) - _padding,
                    Mathf.Min(min.y, max.y) - _padding,
                    Mathf.Max(min.x, max.x) + _padding,
                    Mathf.Max(min.y, max.y) + _padding
                );
            }

            _material.SetVectorArray(HolesId, _holes);
            _material.SetFloat(HoleCountId, count);
        }

        private Vector2 WorldToCanvas(Vector3 worldPoint, RectTransform canvasTransform, Camera uiCamera) {
            var screenPoint = _gameCamera.Camera.WorldToScreenPoint(worldPoint);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasTransform, screenPoint, uiCamera,
                out var localPoint);
            return localPoint;
        }
    }
}
