using System.Collections;
using UnityEngine;

namespace _Game.Scripts {
    public class AudioPlayer : MonoBehaviour {
        [SerializeField] private AudioSource _source;

        private Coroutine _pollingRoutine;
        
        public bool IsPlaying { get; private set; }
        
        public void Play(AudioClip track, float volume = 0.5f, bool loop = false) {
            if (_pollingRoutine != null) {
                StopCoroutine(_pollingRoutine);
            }

            _source.Stop();
            _source.clip = track;
            _source.volume = volume;
            _source.loop = loop;
            _source.Play();

            IsPlaying = true;
            _pollingRoutine = StartCoroutine(StatePolling());
        }

        private IEnumerator StatePolling() {
            yield return new WaitForSeconds(0.1f);

            yield return new WaitWhile(() => _source.isPlaying);

            yield return new WaitForSeconds(0.1f);

            IsPlaying = false;
            _pollingRoutine = null;
            yield return null;
        }
    }
}