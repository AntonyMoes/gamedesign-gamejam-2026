using UnityEngine;

namespace _Game.Scripts.Objects {
    public class StampZone : MonoBehaviour {
        [SerializeField] private Collider2D _collider;
        [SerializeField] private SpriteRenderer _mark;

        public bool IsStamped { get; private set; }

        public bool IsUnder(Stamp stamp) {
            var stampCollider = stamp.Draggable.Collider;
            return _collider.enabled && stampCollider.enabled && _collider.Distance(stampCollider).isOverlapped;
        }

        public void PlaceMark(Stamp stamp) {
            IsStamped = true;
            _mark.color = stamp.MarkColor;
            _mark.gameObject.SetActive(true);
        }
    }
}
