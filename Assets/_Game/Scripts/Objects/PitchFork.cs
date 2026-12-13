using System.Collections.Generic;
using UnityEngine;

namespace _Game.Scripts.Objects {
    public class PitchFork : Instrument {
        [SerializeField] private string _sharpTrack = "stone-sharp";
        [SerializeField] private string _dullTrack = "stone-dull";
        [SerializeField] private float _volume = 0.5f;

        private readonly List<Collider2D> _overlaps = new();
        private readonly HashSet<Gem> _touching = new();
        private readonly HashSet<Gem> _touchingNow = new();
        private ContactFilter2D _filter;

        private void Awake() {
            _filter = ContactFilter2D.noFilter;
        }

        private void OnDisable() {
            _touching.Clear();
        }

        private void FixedUpdate() {
            _touchingNow.Clear();

            var forkCollider = Draggable.Collider;
            if (forkCollider != null && forkCollider.enabled) {
                forkCollider.Overlap(_filter, _overlaps);
                foreach (var hit in _overlaps) {
                    var gem = hit.GetComponentInParent<Gem>();
                    if (gem != null && gem.Draggable.Collider == hit && gem.Draggable.isActiveAndEnabled) {
                        _touchingNow.Add(gem);
                    }
                }
            }

            foreach (var gem in _touchingNow) {
                if (!_touching.Contains(gem)) {
                    PlaySound(gem);
                }
            }

            _touching.Clear();
            _touching.UnionWith(_touchingNow);
        }

        private void PlaySound(Gem gem) {
            var track = gem.Sound == Gem.GemSound.Sharp ? _sharpTrack : _dullTrack;
            AudioController.Instance.Play(track, _volume);
        }
    }
}
