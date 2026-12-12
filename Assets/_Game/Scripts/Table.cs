using UnityEngine;

namespace _Game.Scripts {
    public class Table : MonoBehaviour {
        [SerializeField] private Transform _surface;
        public Vector3 Size => _surface.lossyScale;
        public Vector3 Position => _surface.position;
        public Rect Rect => new Rect((Vector2) Position - (Vector2) Size / 2f, Size);
    }
}
