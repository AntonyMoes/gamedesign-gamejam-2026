using _Game.Scripts.Objects;
using GeneralUtils;
using UnityEngine;

namespace _Game.Scripts.Data {
    public abstract class ArtefactTypeSettings : ScriptableObject {
        [SerializeField] private string _type;
        public string Type => _type;

        [SerializeField] private Sprite[] _sprites;
        public Sprite[] Sprites => _sprites;

        public abstract bool CanBeFake { get; }

        public abstract Artefact Create(Rng rng, bool correct);
    }

    public abstract class ArtefactTypeSettings<TArtefact> : ArtefactTypeSettings where TArtefact : Artefact {
        [SerializeField] private TArtefact _prefab;

        public sealed override Artefact Create(Rng rng, bool correct) {
            var obj = Instantiate(_prefab);
            obj.Type = Type;
            GenerateProperties(obj, rng, correct);
            return obj;
        }

        protected abstract void GenerateProperties(TArtefact artefact, Rng rng, bool correct);
    }
}