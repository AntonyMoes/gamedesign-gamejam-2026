using UnityEngine;

namespace _Game.Scripts.Checks {
    public abstract class CheckableThing : MonoBehaviour {
        [SerializeField] private Collider2D _collider;
        public Collider2D Collider => _collider;
    }
}