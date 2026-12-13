using UnityEngine;

namespace _Game.Scripts.Objects {
    public class UVLight : Instrument {
        private const float ZoneDepthOffset = 0.0005f;

        [SerializeField] private Sprite _zoneSprite;
        [SerializeField] private float _radius = 1f;
        [SerializeField] private Color _zoneColor = new(0.55f, 0.3f, 1f, 0.18f);
        [SerializeField, Range(0f, 1f)] private float _maskAlphaCutoff = 0.5f;
        [SerializeField] private int _maskBackSortingOrder = -100;
        [SerializeField] private int _maskFrontSortingOrder = 100;

        private void Awake() {
            var zone = new GameObject("Zone");
            var zoneTransform = zone.transform;
            zoneTransform.SetParent(transform, false);

            var lossy = transform.lossyScale;
            var spriteSize = _zoneSprite.bounds.size;
            zoneTransform.localScale = new Vector3(
                _radius * 2f / (spriteSize.x * lossy.x),
                _radius * 2f / (spriteSize.y * lossy.y),
                1f);
            var lossyZ = Mathf.Approximately(lossy.z, 0f) ? 1f : lossy.z;
            zoneTransform.localPosition = new Vector3(0f, 0f, ZoneDepthOffset / lossyZ);

            var glow = zone.AddComponent<SpriteRenderer>();
            glow.sprite = _zoneSprite;
            glow.color = _zoneColor;

            var mask = zone.AddComponent<SpriteMask>();
            mask.sprite = _zoneSprite;
            mask.alphaCutoff = _maskAlphaCutoff;
            mask.isCustomRangeActive = true;
            mask.backSortingOrder = _maskBackSortingOrder;
            mask.frontSortingOrder = _maskFrontSortingOrder;
            mask.sortingOrder = _maskBackSortingOrder;
        }
    }
}
