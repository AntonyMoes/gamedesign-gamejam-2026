using System.Collections.Generic;
using System.Linq;
using _Game.Scripts.Checks;
using UnityEngine;

namespace _Game.Scripts.Objects {
    public class RuleBook : MonoBehaviour {
        [SerializeField] private RulePage[] _pages;

        public IEnumerable<CheckableRule> Rules => _pages.SelectMany(page => page.Rules);
    }
}