using DG.Tweening;
using GeneralUtils;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;
using Event = GeneralUtils.Event;

namespace _Game.Scripts.UI {
    public class MainMenu : MonoBehaviour {
        [SerializeField] private string _videoFileName = "MainMenu.mp4";
        [SerializeField] private RawImage _videoImage;
        [SerializeField] private CanvasGroup _group;
        [SerializeField] private CanvasGroup _playGroup;
        [SerializeField] private Button _playButton;
        [SerializeField] private float _buttonFadeDuration = 1f;
        [SerializeField] private float _hideDuration = 0.4f;

        private readonly Event _playClickedEvent = new();
        public IEvent PlayClickedEvent => _playClickedEvent;

        private VideoPlayer _video;
        private RenderTexture _texture;
        private bool _buttonShown;

        public void Show() {
            gameObject.SetActive(true);
            _group.DOKill();
            _group.alpha = 1f;
            _group.blocksRaycasts = true;
            SetButtonVisible(false);
            _buttonShown = false;
            PlayVideo();
        }

        public void Hide() {
            _playGroup.interactable = false;
            _group.blocksRaycasts = false;
            _group.DOKill();
            Fade(_group, 0f, _hideDuration).OnComplete(() => {
                _video.Stop();
                gameObject.SetActive(false);
            });
        }

        public void HideImmediately() {
            gameObject.SetActive(false);
        }

        private void Awake() {
            _playButton.onClick.AddListener(() => _playClickedEvent.Invoke());

            _video = gameObject.AddComponent<VideoPlayer>();
            _video.playOnAwake = false;
            _video.isLooping = false;
            _video.waitForFirstFrame = true;
            _video.audioOutputMode = VideoAudioOutputMode.None;
            _video.renderMode = VideoRenderMode.RenderTexture;
            _video.source = VideoSource.Url;
            _video.prepareCompleted += OnVideoPrepared;
            _video.started += _ => _videoImage.enabled = true;
            _video.loopPointReached += _ => ShowButton();
            _video.errorReceived += (_, _) => ShowButton();

            _videoImage.enabled = false;
        }

        private void Update() {
            if (_buttonShown || _video == null || !_video.isPlaying || _video.length <= 0d) {
                return;
            }

            if (_video.time >= _video.length - _buttonFadeDuration) {
                ShowButton();
            }
        }

        private void OnDestroy() {
            if (_texture != null) {
                _texture.Release();
                Destroy(_texture);
            }
        }

        private void PlayVideo() {
            if (string.IsNullOrEmpty(_videoFileName)) {
                ShowButton();
                return;
            }

            _videoImage.enabled = false;
            _video.url = $"{Application.streamingAssetsPath}/{_videoFileName}";
            _video.Prepare();
        }

        private void OnVideoPrepared(VideoPlayer video) {
            var width = Mathf.Max(1, (int) video.width);
            var height = Mathf.Max(1, (int) video.height);
            if (_texture == null || _texture.width != width || _texture.height != height) {
                if (_texture != null) {
                    _texture.Release();
                    Destroy(_texture);
                }

                _texture = new RenderTexture(width, height, 0);
            }

            _video.targetTexture = _texture;
            _videoImage.texture = _texture;
            _videoImage.enabled = false;

            var fitter = _videoImage.GetComponent<AspectRatioFitter>();
            if (fitter == null) {
                fitter = _videoImage.gameObject.AddComponent<AspectRatioFitter>();
            }

            fitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            fitter.aspectRatio = (float) width / height;

            _video.Play();
        }

        private void ShowButton() {
            if (_buttonShown) {
                return;
            }

            _buttonShown = true;
            _playGroup.interactable = true;
            _playGroup.blocksRaycasts = true;
            _playGroup.DOKill();
            Fade(_playGroup, 1f, _buttonFadeDuration);
        }

        private Tween Fade(CanvasGroup group, float alpha, float duration) {
            return DOTween.To(() => group.alpha, value => group.alpha = value, alpha, duration)
                .SetTarget(group)
                .SetLink(gameObject);
        }

        private void SetButtonVisible(bool visible) {
            _playGroup.DOKill();
            _playGroup.alpha = visible ? 1f : 0f;
            _playGroup.interactable = visible;
            _playGroup.blocksRaycasts = visible;
        }
    }
}
