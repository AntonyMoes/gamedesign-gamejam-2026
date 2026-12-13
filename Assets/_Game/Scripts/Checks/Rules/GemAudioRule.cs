using System;
using _Game.Scripts.Checks.Properties;
using _Game.Scripts.Objects;

namespace _Game.Scripts.Checks.Rules {
    public class GemAudioRule : CheckableRule {
        public override Discrepancy FindDiscrepancy(CheckableProperty property) {
            return null;
        }

        protected override Discrepancy FindDiscrepancyBetween(CheckableProperty property1, CheckableProperty property2) {
            if (property1 is not GemVisualProperty gemVisual) {
                return null;
            }

            if (property2 is not GemAudioProperty gemAudio) {
                return null;
            }

            var correctSound = GetSoundFor(gemVisual.Color, gemVisual.Shape, true);
            if (correctSound == gemAudio.Sound) {
                return null;
            }

            return new Discrepancy {
                Text = "Звук камня не соответствует его цвету и форме"
            };
        }

        public static Gem.GemSound GetSoundFor(Gem.GemColor color, Gem.GemShape shape, bool correct) {
            return (color, shape) switch {
                (Gem.GemColor.Blue, _) => correct ? Gem.GemSound.Sharp : Gem.GemSound.Dull,
                (Gem.GemColor.Red, Gem.GemShape.Square) => correct ? Gem.GemSound.Dull : Gem.GemSound.Sharp,
                (Gem.GemColor.Red, Gem.GemShape.Circle) => correct ? Gem.GemSound.Sharp : Gem.GemSound.Dull,
                (Gem.GemColor.Green, Gem.GemShape.Square) => correct ? Gem.GemSound.Sharp : Gem.GemSound.Dull,
                (Gem.GemColor.Green, Gem.GemShape.Circle) => correct ? Gem.GemSound.Dull : Gem.GemSound.Sharp,
                _ => throw new ArgumentOutOfRangeException()
            };
        }
    }
}