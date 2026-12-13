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

        public override bool CanBeFake(ArtefactTypeSettings artefactType, LevelSettings levelSettings) {
            return artefactType.Sprites.Distinct().Count() > 1;
        }

        public override void TrySetFromArtefact(Artefact artefact, LevelSettings levelSettings, bool correct, Rng rng) {
            var typeConfig = levelSettings.Artefacts.FirstOrDefault(settings => settings.Type == artefact.Type);
            var otherSprites = typeConfig == null
                ? new Sprite[0]
                : typeConfig.Sprites.Where(sprite => sprite != artefact.Sprite).Distinct().ToArray();

            _image.sprite = correct || otherSprites.Length == 0 ? artefact.Sprite : rng.NextChoice(otherSprites);
        }
    }
}