using UnityEngine;

namespace _Game.Scripts.Checks {
    public abstract class CheckableRule : CheckableThing {
        public abstract Discrepancy FindDiscrepancy(CheckableProperty property);

        public Discrepancy FindDiscrepancy(CheckableProperty property1, CheckableProperty property2) {
            return FindDiscrepancyBetween(property1, property2) ?? FindDiscrepancyBetween(property2, property1);
        }

        protected abstract Discrepancy FindDiscrepancyBetween(CheckableProperty property1, CheckableProperty property2);
    }
}