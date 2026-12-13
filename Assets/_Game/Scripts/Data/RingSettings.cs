using System;
using System.Linq;
using _Game.Scripts.Checks.Rules;
using _Game.Scripts.Objects;
using GeneralUtils;
using UnityEngine;

namespace _Game.Scripts.Data {
    [CreateAssetMenu(fileName = nameof(RingSettings), menuName = nameof(RingSettings))]
    public class RingSettings : ArtefactTypeSettings<Ring> {
        [SerializeField] private RingVariant[] _variants;

        public override Sprite[] Sprites => _variants.Select(variant => variant.Sprite).ToArray();

        public override bool CanBeFake => true;

        protected override void GenerateProperties(Ring artefact, Rng rng, bool correct) {
            var candidates = _variants
                .Where(candidate => RingEngravingRule.IsCorrect(candidate.Signet, candidate.Engraving) == correct)
                .ToArray();
            if (candidates.Length == 0) {
                Debug.LogError($"{name}: no ring variant with correct = {correct}");
                candidates = _variants;
            }

            var variant = rng.NextChoice(candidates);

            artefact.Sprite = variant.Sprite;
            artefact.Signet = variant.Signet;
            artefact.Engraving = variant.Engraving;
        }

        
        [Serializable]
        private class RingVariant {
            public Sprite Sprite;
            public Ring.SignetForm Signet;
            public Ring.EngravingType Engraving;
        }
    }
}