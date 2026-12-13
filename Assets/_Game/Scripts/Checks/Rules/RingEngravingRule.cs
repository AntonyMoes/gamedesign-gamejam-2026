using System;
using _Game.Scripts.Checks.Properties;
using _Game.Scripts.Objects;

namespace _Game.Scripts.Checks.Rules {
    public class RingEngravingRule : CheckableRule {
        public override Discrepancy FindDiscrepancy(CheckableProperty property) {
            if (property is not RingVisualProperty ringVisual) {
                return null;
            }

            return IsCorrect(ringVisual.Signet, ringVisual.Engraving)
                ? null
                : new Discrepancy {
                    Text = "Кольцо с такой формой печатки и таким состоянием гравировки - подделка"
                };
        }

        protected override Discrepancy FindDiscrepancyBetween(CheckableProperty property1, CheckableProperty property2) {
            return null;
        }

        public static bool IsCorrect(Ring.SignetForm signet, Ring.EngravingType engraving) {
            return (signet, engraving) switch {
                (Ring.SignetForm.Square, Ring.EngravingType.Yes) => true,
                (Ring.SignetForm.Rectangle, Ring.EngravingType.Yes) => true,
                (Ring.SignetForm.Triangle, Ring.EngravingType.No) => true,
                (Ring.SignetForm.Circle, Ring.EngravingType.No) => true,
                _ => false
            };
        }
    }
}