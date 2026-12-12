using _Game.Scripts.Data;
using _Game.Scripts.Objects;
using GeneralUtils;
using TMPro;
using UnityEngine;

namespace _Game.Scripts.Checks.Properties {
    public class ArtefactTypeProperty : CheckableProperty {
        [SerializeField] TextMeshProUGUI _type;

        public string Type { get; private set; }

        public override void TrySetFromArtefact(Artefact artefact, LevelSettings levelSettings, bool correct, Rng rng) {
            if (correct) {
                Type = artefact.Type;
            } else {
                do {
                    Type = rng.NextChoice(levelSettings.Artefacts).Type;
                } while (Type == artefact.Type);
            }

            _type.text = $"Тип: {Type}";
        }
    }
}