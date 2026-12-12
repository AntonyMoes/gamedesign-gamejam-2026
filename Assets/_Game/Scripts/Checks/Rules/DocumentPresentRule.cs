using System.Linq;
using _Game.Scripts.Checks.Properties;
using UnityEngine;

namespace _Game.Scripts.Checks.Rules {
    public class DocumentPresentRule : CheckableRule {
        [SerializeField] private string _type;

        public override Discrepancy FindDiscrepancy(CheckableProperty property) {
            if (property is not DocumentPresentProperty documentPresent) {
                return null;
            }

            if (documentPresent.PresentDocuments.Any(document => document.Type == _type)) {
                return null;
            }

            return new Discrepancy {
                Text = $"Отсутствует документ {_type}"
            };
        }

        protected override Discrepancy FindDiscrepancyBetween(CheckableProperty property1, CheckableProperty property2) {
            return null;
        }
    }
}