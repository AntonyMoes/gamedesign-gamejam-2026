using UnityEngine;

namespace _Game.Scripts.Objects {
    [RequireComponent(typeof(SpriteRenderer))]
    public class SpriteOutline : MonoBehaviour {
        private const float DepthOffset = 0.001f;

        [SerializeField] private float _width = 0.03f;
        [SerializeField] private Color _color = new(0.17f, 0.11f, 0.08f, 1f);

        private void Awake() {
            var source = GetComponent<SpriteRenderer>();
            if (source.sprite == null) {
                return;
            }

            var outline = new GameObject("Outline").AddComponent<SpriteRenderer>();
            outline.sprite = source.sprite;
            outline.color = _color;
            outline.sortingLayerID = source.sortingLayerID;
            outline.sortingOrder = source.sortingOrder;

            var worldSize = source.bounds.size;
            var scale = new Vector3(
                (worldSize.x + _width * 2f) / worldSize.x,
                (worldSize.y + _width * 2f) / worldSize.y,
                1f);
            var spriteCenter = (Vector2) source.sprite.bounds.center;
            var lossyZ = Mathf.Approximately(transform.lossyScale.z, 0f) ? 1f : transform.lossyScale.z;

            var outlineTransform = outline.transform;
            outlineTransform.SetParent(transform, false);
            outlineTransform.localScale = scale;
            outlineTransform.localPosition = new Vector3(
                spriteCenter.x * (1f - scale.x),
                spriteCenter.y * (1f - scale.y),
                DepthOffset / lossyZ);
        }
    }
}
