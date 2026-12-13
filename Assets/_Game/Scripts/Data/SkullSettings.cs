using System;
using System.Linq;
using _Game.Scripts.Checks.Rules;
using _Game.Scripts.Objects;
using GeneralUtils;
using UnityEngine;

namespace _Game.Scripts.Data {
    [CreateAssetMenu(fileName = nameof(SkullSettings), menuName = nameof(SkullSettings))]
    public class SkullSettings : ArtefactTypeSettings<Skull> {
        [SerializeField] private SkullVariant[] _variants;

        public override Sprite[] Sprites => _variants.Select(variant => variant.Sprite).ToArray();

        public override bool CanBeFake => true;

        protected override void GenerateProperties(Skull artefact, Rng rng, bool correct) {
            var variant = rng.NextChoice(_variants);
            var uvColors = rng.NextShuffle((Skull.UltraVioletColor[]) Enum.GetValues(typeof(Skull.UltraVioletColor)));

            artefact.Sprite = variant.Sprite;
            artefact.Jaw = variant.Jaw;
            artefact.Stitches = variant.Stitches;

            var color = uvColors.FirstOrDefault(color =>
                SkullUVColorRule.IsCorrect(variant.Jaw, variant.Stitches, color) == correct);
            artefact.UVColor = color;
        }

        
        [Serializable]
        private class SkullVariant {
            public Sprite Sprite;
            public Skull.SkullJaw Jaw;
            public Skull.SkullStitches Stitches;
        }
    }
}