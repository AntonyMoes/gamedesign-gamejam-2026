using System;
using UnityEngine;

namespace _Game.Scripts {
    public class TempDraggableRegistry : MonoBehaviour {
        [SerializeField] private Transform _draggableContainer;
        [SerializeField] private TableDragController _dragController;

        private void Start() {
            foreach (var draggable in _draggableContainer.GetComponentsInChildren<Draggable>()) {
                _dragController.Register(draggable);
            }
        }
    }
}