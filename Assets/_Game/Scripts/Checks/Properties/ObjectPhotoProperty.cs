using UnityEngine;
using UnityEngine.UI;

namespace _Game.Scripts.Checks.Properties {
    public class ObjectPhotoProperty : CheckableProperty {
        [SerializeField] private SpriteRenderer _sprite;
        [SerializeField] private Image _image;
        public Sprite Sprite => _sprite ? _sprite.sprite : _image.sprite;
    }
}