using UnityEngine;

namespace _Game.Scripts.Drag {
    public class Draggable : MonoBehaviour {
        [SerializeField] private Collider2D _collider;
        public Collider2D Collider => _collider;
    }
}
