using _Game.Scripts.Checks.Properties;

namespace _Game.Scripts.Checks.Rules {
    public class CorrectArtefactTypeRule : CheckableRule{
        public override Discrepancy FindDiscrepancy(CheckableProperty property) {
            return null;
        }
        protected override Discrepancy FindDiscrepancyBetween(CheckableProperty property1, CheckableProperty property2) {
            if (property1 is not ArtefactTypeProperty artefactType) {
                return null;
            }

            if (property2 is not ObjectVisualProperty objectVisual) {
                return null;
            }

            if (artefactType.Type == objectVisual.Type) {
                return null;
            }

            return new Discrepancy {
                Text = "Тип объекта не соответствует объекту"
            };
        }
    }
}