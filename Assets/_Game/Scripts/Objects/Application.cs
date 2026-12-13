using UnityEngine;

namespace _Game.Scripts.Objects {
    public class Application : Document {
        [SerializeField] private StampZone _stampZone;
        public StampZone StampZone => _stampZone;
    }
}
