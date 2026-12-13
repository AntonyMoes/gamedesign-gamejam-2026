using UnityEngine;

namespace _Game.Scripts.Objects {
    public class Table : MonoBehaviour {
        [SerializeField] private Transform _surface;
        public Vector3 Size => _surface.lossyScale;
        public Vector3 Position => _surface.position;
        public Rect Rect => new Rect((Vector2) Position - (Vector2) Size / 2f, Size);

        [SerializeField] private Transform _objectLayer;
        public Transform ObjectLayer => _objectLayer;

        [SerializeField] private Transform _bookPosition;
        public Vector3 BookPosition => _bookPosition.position;

        [SerializeField] private Transform[] _stampPositions;
        public Transform[] StampPositions => _stampPositions;

        [SerializeField] private Transform _tutorialNotesPosition;
        public Vector3 TutorialNotesPosition => _tutorialNotesPosition.position;

        [SerializeField] private Transform _instrumentsPosition;
        public Vector3 InstrumentsPosition => _instrumentsPosition.position;
    }
}
