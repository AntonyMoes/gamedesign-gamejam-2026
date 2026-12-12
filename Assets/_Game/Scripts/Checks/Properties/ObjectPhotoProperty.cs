using System.Linq;
using _Game.Scripts.Data;
using _Game.Scripts.Objects;
using GeneralUtils;
using UnityEngine;
using UnityEngine.UI;

namespace _Game.Scripts.Checks.Properties {
    public class ObjectPhotoProperty : CheckableProperty {
        [SerializeField] private Image _image;
        public Sprite Sprite =>  _image.sprite;

        public override void TrySetFromArtefact(Artefact artefact, LevelSettings levelSettings, bool correct, Rng rng) {
            if (correct) {
                _image.sprite = artefact.Sprite;
            } else {
                var typeConfig = levelSettings.Artefacts.First(settings => settings.Type == artefact.Type);
                do {
                    _image.sprite = rng.NextChoice(typeConfig.Sprites);
                } while (_image.sprite == artefact.Sprite);
            }
        }
    }
}