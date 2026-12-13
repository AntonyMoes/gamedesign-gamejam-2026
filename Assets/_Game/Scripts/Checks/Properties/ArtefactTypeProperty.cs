using System.Linq;
using _Game.Scripts.Data;
using _Game.Scripts.Objects;
using GeneralUtils;
using TMPro;
using UnityEngine;

namespace _Game.Scripts.Checks.Properties {
    public class ArtefactTypeProperty : CheckableProperty {
        [SerializeField] TextMeshProUGUI _type;

        public string Type { get; private set; }

        public override bool CanBeFake(ArtefactTypeSettings artefactType, LevelSettings levelSettings) {
            return levelSettings.Artefacts.Any(settings => settings.Type != artefactType.Type);
        }

        public override void TrySetFromArtefact(Artefact artefact, LevelSettings levelSettings, bool correct, Rng rng) {
            var otherTypes = levelSettings.Artefacts
                .Select(settings => settings.Type)
                .Where(type => type != artefact.Type)
                .Distinct()
                .ToArray();

            Type = correct || otherTypes.Length == 0 ? artefact.Type : rng.NextChoice(otherTypes);

            _type.text = $"Тип: {Type}";
        }
    }
}