using System.Collections.Generic;

namespace _Game.Scripts.Checks {
    public class DecisionScorer {
        private readonly int _correctPoints;
        private readonly int _wrongPoints;

        public DecisionScorer(int correctPoints, int wrongPoints) {
            _correctPoints = correctPoints;
            _wrongPoints = wrongPoints;
        }

        public int Score { get; private set; }
        public int Correct { get; private set; }
        public int Wrong { get; private set; }

        public bool ScoreDecision(bool approved, IReadOnlyList<CheckableRule> rules,
            IReadOnlyList<CheckableProperty> properties) {
            var hasDiscrepancy = FindDiscrepancy(rules, properties) != null;
            var correct = approved != hasDiscrepancy;

            if (correct) {
                Correct++;
                Score += _correctPoints;
            } else {
                Wrong++;
                Score += _wrongPoints;
            }

            return correct;
        }

        public static Discrepancy FindDiscrepancy(IReadOnlyList<CheckableRule> rules,
            IReadOnlyList<CheckableProperty> properties) {
            foreach (var rule in rules) {
                foreach (var property in properties) {
                    var discrepancy = rule.FindDiscrepancy(property);
                    if (discrepancy != null) {
                        return discrepancy;
                    }
                }

                for (var i = 0; i < properties.Count; i++) {
                    for (var j = i + 1; j < properties.Count; j++) {
                        var discrepancy = rule.FindDiscrepancy(properties[i], properties[j]);
                        if (discrepancy != null) {
                            return discrepancy;
                        }
                    }
                }
            }

            return null;
        }
    }
}
