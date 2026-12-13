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
            RingVariant variant;
            do {
                variant = rng.NextChoice(_variants);
            } while (RingEngravingRule.IsCorrect(variant.Signet, variant.Engraving) != correct);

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