using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace _Game.Scripts {
    public class AudioController : MonoBehaviour {
        [SerializeField] private AudioPlayer _playerPrefab;
        [SerializeField] private Transform _playerHost;
        [SerializeField] private AudioClip[] _clips;

        private readonly List<AudioPlayer> _pool = new();
        
        public static AudioController Instance { get; private set; }

        private void Awake() {
            Instance = this;
        }

        public void Play(string track, float volume = 0.5f, bool loop = false) {
            var clip = _clips.FirstOrDefault(clip => clip.name == track);
            if (clip == null) {
                Debug.LogError($"Audio clip \"{track}\" not found!");
                return;
            }
            
            var player = _pool.FirstOrDefault(player => !player.IsPlaying);
            if (player == null) {
                player = Instantiate(_playerPrefab, _playerHost);
                player.gameObject.SetActive(true);
                _pool.Add(player);
            }

            player.Play(clip, volume, loop);
        }
    }
}