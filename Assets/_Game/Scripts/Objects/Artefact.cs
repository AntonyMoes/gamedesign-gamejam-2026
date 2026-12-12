using _Game.Scripts.Checks;
using _Game.Scripts.Drag;
using UnityEngine;

namespace _Game.Scripts.Objects {
    public class Artefact : MonoBehaviour, IDraggable {
        [SerializeField] private Draggable _draggable;
        public Draggable Draggable => _draggable;

        [SerializeField] private CheckableProperty[] _properties;
        public CheckableProperty[] Properties => _properties;

        public string Type;
        public Sprite Sprite;
    }
}