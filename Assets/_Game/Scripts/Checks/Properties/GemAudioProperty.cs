using _Game.Scripts.Data;
using _Game.Scripts.Objects;
using GeneralUtils;
using UnityEngine;

namespace _Game.Scripts.Checks.Properties {
    public class GemAudioProperty : CheckableProperty {
        public Gem.GemSound Sound { get; private set; }

        public override void TrySetFromArtefact(Artefact artefact, LevelSettings levelSettings, bool correct, Rng rng) {
            base.TrySetFromArtefact(artefact, levelSettings, correct, rng);

            var gem = (Gem) artefact;
            Sound = gem.Sound;

            Debug.LogError($"SOUND: {Sound}"); // TODO remove after tuning fork comes
        }
    }
}