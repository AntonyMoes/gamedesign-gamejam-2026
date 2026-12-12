using UnityEngine;

namespace _Game.Scripts.Checks.Properties {
    public class ObjectVisualProperty : CheckableProperty {
        [SerializeField] private SpriteRenderer _sprite;
        public Sprite Sprite => _sprite.sprite;
    }
}