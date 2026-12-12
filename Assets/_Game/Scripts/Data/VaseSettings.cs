using _Game.Scripts.Objects;
using GeneralUtils;
using UnityEngine;

namespace _Game.Scripts.Data {
    [CreateAssetMenu(fileName = nameof(VaseSettings), menuName = nameof(VaseSettings))]
    public class VaseSettings : ArtefactTypeSettings<Artefact> {
        public override bool CanBeFake => false;

        protected override void GenerateProperties(Artefact artefact, Rng rng, bool correct) {
            var sprite = rng.NextChoice(Sprites);
            artefact.Sprite = sprite;
        }
    }
}