using _Game.Scripts.Drag;
using UnityEngine;

namespace _Game.Scripts.Objects {
    public class Stamp : MonoBehaviour, IDraggable {
        [SerializeField] private Draggable _draggable;
        public Draggable Draggable => _draggable;

        [SerializeField] private bool _approves;
        public bool Approves => _approves;

        [SerializeField] private Color _markColor = Color.green;
        public Color MarkColor => _markColor;
    }
}
