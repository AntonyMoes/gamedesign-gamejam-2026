using _Game.Scripts.Drag;
using UnityEngine;

namespace _Game.Scripts.Objects {
    public class TutorialNote : MonoBehaviour, IDraggable {
        [SerializeField] private Draggable _draggable;
        public Draggable Draggable => _draggable;
    }
}
