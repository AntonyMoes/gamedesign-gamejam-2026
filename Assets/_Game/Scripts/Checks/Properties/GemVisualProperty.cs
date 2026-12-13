using _Game.Scripts.Data;
using _Game.Scripts.Objects;
using GeneralUtils;

namespace _Game.Scripts.Checks.Properties {
    public class GemVisualProperty : ObjectVisualProperty {
        public Gem.GemColor Color { get; private set; }
        public Gem.GemShape Shape { get; private set; }

        public override void TrySetFromArtefact(Artefact artefact, LevelSettings levelSettings, bool correct, Rng rng) {
            base.TrySetFromArtefact(artefact, levelSettings, correct, rng);

            var gem = (Gem) artefact;
            Color = gem.Color;
            Shape = gem.Shape;
        }
    }
}