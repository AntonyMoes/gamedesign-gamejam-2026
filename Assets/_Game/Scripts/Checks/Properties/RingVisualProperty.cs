using _Game.Scripts.Data;
using _Game.Scripts.Objects;
using GeneralUtils;

namespace _Game.Scripts.Checks.Properties {
    public class RingVisualProperty : ObjectVisualProperty {
        
        public Ring.SignetForm Signet { get; private set; }
        public Ring.EngravingType Engraving { get; private set; }
        
        public override void TrySetFromArtefact(Artefact artefact, LevelSettings levelSettings, bool correct, Rng rng) {
            base.TrySetFromArtefact(artefact, levelSettings, correct, rng);

            var ring = (Ring) artefact;
            Signet = ring.Signet;
            Engraving = ring.Engraving;
        }
    }
}