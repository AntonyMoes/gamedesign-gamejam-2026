using _Game.Scripts.Checks.Properties;
using _Game.Scripts.Objects;

namespace _Game.Scripts.Checks.Rules {
    public class SkullUVColorRule : CheckableRule {
        public override Discrepancy FindDiscrepancy(CheckableProperty property) {
            return null;
        }

        protected override Discrepancy FindDiscrepancyBetween(CheckableProperty property1, CheckableProperty property2) {
            if (property1 is not SkullVisualProperty skullVisual) {
                return null;
            }

            if (property2 is not SkullUVProperty skullUV) {
                return null;
            }

            if (IsCorrect(skullVisual.Jaw, skullVisual.Stitches, skullUV.UVColor)) {
                return null;
            }

            return new Discrepancy {
                Text = "Цвет черепа под ультрафиолетом говорит о том, что череп поддельный"
            };
        }

        public static bool IsCorrect(Skull.SkullJaw jaw, Skull.SkullStitches stitches, Skull.UltraVioletColor uvColor) {
            if (uvColor == Skull.UltraVioletColor.None) {
                if (!(jaw == Skull.SkullJaw.Missing && stitches == Skull.SkullStitches.Present)) {
                    return false;
                }
            }

            if (uvColor == Skull.UltraVioletColor.Green && stitches == Skull.SkullStitches.Present) {
                return true;
            }

            if (jaw == Skull.SkullJaw.Missing && uvColor == Skull.UltraVioletColor.Blue) {
                return false;
            }

            return true;
        }
    }
}