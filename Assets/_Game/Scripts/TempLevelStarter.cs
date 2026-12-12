using System.Linq;
using _Game.Scripts.Drag;
using _Game.Scripts.Objects;
using UnityEngine;

namespace _Game.Scripts {
    public class TempLevelStarter : MonoBehaviour {
        [SerializeField] private Transform _draggableContainer;
        [SerializeField] private TableDragController _dragController;
        [SerializeField] private DiscrepancySearchModeController _discrepancySearchModeController;

        private void Start() {
            foreach (var draggable in _draggableContainer.GetComponentsInChildren<Draggable>()) {
                _dragController.Register(draggable);
            }

            var ruleBook = _draggableContainer.GetComponentInChildren<RuleBook>();
            _discrepancySearchModeController.SetRules(ruleBook.Rules.ToArray());
        }
    }
}