using System;
using System.Linq;
using _Game.Scripts.Checks.Rules;
using _Game.Scripts.Objects;
using GeneralUtils;
using UnityEngine;

namespace _Game.Scripts.Data {
    [CreateAssetMenu(fileName = nameof(GemSettings), menuName = nameof(GemSettings))]
    public class GemSettings : ArtefactTypeSettings<Gem> {
        [SerializeField] private GemVariant[] _variants;

        public override Sprite[] Sprites => _variants.Select(variant => variant.Sprite).ToArray();

        public override bool CanBeFake => true;

        protected override void GenerateProperties(Gem artefact, Rng rng, bool correct) {
            var variant = rng.NextChoice(_variants);
            var sound = GemAudioRule.GetSoundFor(variant.Color, variant.Shape, correct);

            artefact.Sprite = variant.Sprite;
            artefact.Color = variant.Color;
            artefact.Shape = variant.Shape;
            artefact.Sound = sound;
        }

        
        [Serializable]
        private class GemVariant {
            public Sprite Sprite;
            public Gem.GemColor Color;
            public Gem.GemShape Shape;
        }
    }
}