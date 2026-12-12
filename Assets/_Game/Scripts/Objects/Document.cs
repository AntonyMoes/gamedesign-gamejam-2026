using _Game.Scripts.Checks;
using _Game.Scripts.Drag;
using UnityEngine;

namespace _Game.Scripts.Objects {
    public class Document : MonoBehaviour, IDraggable {
        [SerializeField] private Draggable _draggable;
        public Draggable Draggable => _draggable;

        [SerializeField] private string _type;
        public string Type => _type;

        [SerializeField] private CheckableProperty[] _properties;
        public CheckableProperty[] Properties => _properties;
    }
}