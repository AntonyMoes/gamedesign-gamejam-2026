using _Game.Scripts.Checks.Properties;

namespace _Game.Scripts.Checks.Rules {
    public class CurrentDateRule : CheckableRule{
        public override Discrepancy FindDiscrepancy(CheckableProperty property) {
            return null;
        }
        
        protected override Discrepancy FindDiscrepancyBetween(CheckableProperty property1, CheckableProperty property2) {
            if (property1 is not CurrentDateTimeProperty source) {
                return null;
            }

            if (property2 is not CurrentDateProperty currentDateProperty) {
                return null;
            }

            if (source.Time.Date == currentDateProperty.Date) {
                return null;
            }

            return new Discrepancy {
                Text = "Дата на документе не соответствует текущей"
            };
        }
    }
}