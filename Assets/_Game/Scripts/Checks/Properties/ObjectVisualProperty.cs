using System.Linq;
using _Game.Scripts.Data;
using _Game.Scripts.Objects;
using GeneralUtils;
using UnityEngine;

namespace _Game.Scripts.Checks.Properties {
    public class ObjectVisualProperty : CheckableProperty {
        [SerializeField] private SpriteRenderer _sprite;
        public Sprite Sprite => _sprite.sprite;
        
        public string Type { get; private set; }

        public override void TrySetFromArtefact(Artefact artefact, LevelSettings levelSettings, bool correct, Rng rng) {
            _sprite.sprite = artefact.Sprite;
            Type = artefact.Type;
            FitColliderToSprite();
        }

        private void FitColliderToSprite() {
            var sprite = _sprite.sprite;
            if (sprite == null || Collider is not BoxCollider2D box) {
                return;
            }

            var bounds = sprite.bounds;
            box.offset = bounds.center;
            box.size = bounds.size;
        }
    }
}
