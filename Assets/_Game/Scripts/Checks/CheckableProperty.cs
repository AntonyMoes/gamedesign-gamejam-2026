using _Game.Scripts.Data;
using _Game.Scripts.Objects;
using GeneralUtils;
using UnityEngine;

namespace _Game.Scripts.Checks {
    public abstract class CheckableProperty : CheckableThing {
        public virtual void TrySetFromArtefact(Artefact artefact, LevelSettings levelSettings, bool correct, Rng rng) { }
    }
}