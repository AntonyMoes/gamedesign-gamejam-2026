using UnityEngine;

namespace _Game.Scripts {
    public class Table : MonoBehaviour {
        [SerializeField] private Transform _surface;
        public Vector3 Size => _surface.lossyScale;
        public Vector3 Position => _surface.position;
    }
}