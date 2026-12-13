using _Game.Scripts.Data;
using _Game.Scripts.Objects;
using GeneralUtils;
using UnityEngine;

namespace _Game.Scripts.Checks.Properties {
    public class SkullUVProperty : CheckableProperty {
        private const float GlowDepthOffset = -0.0005f;

        [SerializeField] private SpriteRenderer _source;
        [SerializeField] private Color _blueColor = new(0.3f, 0.55f, 1f, 1f);
        [SerializeField] private Color _greenColor = new(0.35f, 1f, 0.4f, 1f);

        private SpriteRenderer _glow;

        public Skull.UltraVioletColor UVColor { get; private set; }

        public override void TrySetFromArtefact(Artefact artefact, LevelSettings levelSettings, bool correct, Rng rng) {
            base.TrySetFromArtefact(artefact, levelSettings, correct, rng);

            var skull = (Skull) artefact;
            UVColor = skull.UVColor;

            UpdateGlow(skull.Sprite);
        }

        private void UpdateGlow(Sprite sprite) {
            if (UVColor == Skull.UltraVioletColor.None) {
                if (_glow != null) {
                    _glow.enabled = false;
                }

                return;
            }

            if (_glow == null) {
                _glow = new GameObject("UVGlow").AddComponent<SpriteRenderer>();
                var glowTransform = _glow.transform;
                glowTransform.SetParent(_source.transform, false);

                var lossyZ = _source.transform.lossyScale.z;
                lossyZ = Mathf.Approximately(lossyZ, 0f) ? 1f : lossyZ;
                glowTransform.localPosition = new Vector3(0f, 0f, GlowDepthOffset / lossyZ);

                _glow.maskInteraction = SpriteMaskInteraction.VisibleInsideMask;
                _glow.sortingLayerID = _source.sortingLayerID;
                _glow.sortingOrder = _source.sortingOrder;
            }

            _glow.sprite = sprite;
            _glow.color = UVColor == Skull.UltraVioletColor.Blue ? _blueColor : _greenColor;
            _glow.enabled = true;
        }
    }
}
