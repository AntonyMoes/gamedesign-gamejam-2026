using _Game.Scripts.Checks.Properties;

namespace _Game.Scripts.Checks.Rules {
    public class PhotoMatchVisualRule : CheckableRule {
        public override Discrepancy FindDiscrepancy(CheckableProperty property) => null;
        protected override Discrepancy FindDiscrepancyBetween(CheckableProperty property1, CheckableProperty property2) {
            if (property1 is not ObjectVisualProperty visual) {
                return null;
            }

            if (property2 is not ObjectPhotoProperty photo) {
                return null;
            }

            if (visual.Sprite == photo.Sprite) {
                return null;
            }

            return new Discrepancy {
                Text = "Фото не соответствует объекту"
            };
        }
    }
}