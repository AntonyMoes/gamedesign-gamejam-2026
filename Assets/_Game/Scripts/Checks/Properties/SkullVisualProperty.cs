using _Game.Scripts.Data;
using _Game.Scripts.Objects;
using GeneralUtils;

namespace _Game.Scripts.Checks.Properties {
    public class SkullVisualProperty : ObjectVisualProperty {
        public Skull.SkullJaw Jaw { get; private set; }
        public Skull.SkullStitches Stitches { get; private set; }

        public override void TrySetFromArtefact(Artefact artefact, LevelSettings levelSettings, bool correct, Rng rng) {
            base.TrySetFromArtefact(artefact, levelSettings, correct, rng);

            var skull = (Skull) artefact;
            Jaw = skull.Jaw;
            Stitches = skull.Stitches;
        }
    }
}