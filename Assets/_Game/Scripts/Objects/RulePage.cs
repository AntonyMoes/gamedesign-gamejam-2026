using _Game.Scripts.Checks;
using UnityEngine;

namespace _Game.Scripts.Objects {
    public class RulePage : MonoBehaviour {
        [SerializeField] private CheckableRule[] _rules;
        public CheckableRule[] Rules => _rules;
        
    }
}