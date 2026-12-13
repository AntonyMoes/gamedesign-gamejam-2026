using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using _Game.Scripts.Checks;
using _Game.Scripts.Data;
using _Game.Scripts.Drag;
using _Game.Scripts.Objects;
using _Game.Scripts.UI;
using DG.Tweening;
using GeneralUtils;
using UnityEngine;

namespace _Game.Scripts {
    public class LevelController : MonoBehaviour {
        [SerializeField] private Table _table;
        [SerializeField] private GameCameraController _gameCamera;
        [SerializeField] private RuleBook _bookPrefab;
        [SerializeField] private Stamp[] _stampPrefabs;
        [SerializeField] private TableDragController _tableDragController;
        [SerializeField] private DiscrepancySearchModeController _discrepancySearchModeController;
        [SerializeField] private Clock _clock;
        [SerializeField] private Bell _bell;
        [SerializeField] private EndDayScreen _endDayScreen;

        [SerializeField] private Vector2 _spawnSpread = new(2f, 1f);
        [SerializeField] private float _flyInDuration = 0.6f;
        [SerializeField] private float _flyOutDuration = 0.45f;
        [SerializeField] private float _flyStagger = 0.1f;
        [SerializeField] private float _offscreenMargin = 0.5f;
        [SerializeField] private Vector2 _tutorialStackOffset = new(0.12f, -0.12f);
        [SerializeField] private Vector2 _slotOverflowOffset = new(0.25f, 0.25f);
        [SerializeField] private string _stampTrack = "Штамп";
        [SerializeField] private float _stampVolume = 0.6f;

        private readonly Event<bool> _applicationProcessedEvent = new();
        public IEvent<bool> ApplicationProcessedEvent => _applicationProcessedEvent;

        private readonly List<Stamp> _stamps = new();
        private readonly List<Draggable> _applicationObjects = new();
        private readonly List<CheckableProperty> _applicationProperties = new();
        private DecisionScorer _scorer;

        private RuleBook _book;
        private CheckableRule[] _rules;
        private Rng _rng;
        private GameSettings _gameSettings;
        private LevelSettings _levelSettings;
        private IDisposable _droppedSubscription;
        private IDisposable _bellSubscription;

        private LevelState _state;
        private StampZone _stampZone;
        private bool _approved;
        private int _applicationIndex;
        private float _shiftElapsed;
        private bool _shiftRunning;

        private bool[] _shouldBeFake;
        private bool ShouldCurrentBeFake => _shouldBeFake[_applicationIndex];

        public DecisionScorer Scorer => _scorer;

        private bool IsShiftOver => _shiftElapsed >= _gameSettings.ShiftDurationSeconds;

        public void StartLevel(GameSettings gameSettings, LevelSettings levelSettings) {
            _rng = new Rng((int) DateTime.Now.Ticks);
            _gameSettings = gameSettings;
            _levelSettings = levelSettings;
            _scorer = new DecisionScorer(_gameSettings.CorrectDecisionPoints, _gameSettings.WrongDecisionPoints);

            _book = CreateTableObject(_bookPrefab);
            _book.transform.position = _table.BookPosition;
            _book.SetPages(_levelSettings.RulePages);
            _rules = _book.Rules.ToArray();

            var slotIndex = 0;
            foreach (var stampPrefab in _stampPrefabs) {
                var stamp = CreateTableObject(stampPrefab);
                PlaceInSlot(stamp.transform, slotIndex++);
                _stamps.Add(stamp);
            }

            foreach (var instrumentPrefab in _levelSettings.Instruments) {
                var instrument = CreateTableObject(instrumentPrefab);
                PlaceInSlot(instrument.transform, slotIndex++);
            }

            CreateTutorialNotes();

            _droppedSubscription?.Dispose();
            _droppedSubscription = _tableDragController.DroppedEvent.Subscribe(OnDropped);
            _bellSubscription?.Dispose();
            _bellSubscription = _bell.RungEvent.Subscribe(OnBellRung);

            _discrepancySearchModeController.SetRules(_rules);

            _applicationIndex = -1;
            _shiftElapsed = 0f;
            _shiftRunning = false;
            UpdateClock();

            var fakes = Mathf.RoundToInt(_levelSettings.FakeProbability * _levelSettings.NumberOfArtefacts);
            var range = Enumerable.Range(0, _levelSettings.NumberOfArtefacts).Select(i => i < fakes);
            _shouldBeFake = _rng.NextShuffle(range).ToArray();

            SetState(LevelState.NotStarted);
        }

        private void CreateTutorialNotes() {
            var notes = _levelSettings.TutorialNotes;
            for (var i = notes.Length - 1; i >= 0; i--) {
                var note = CreateTableObject(notes[i]);

                var position = (Vector2) _table.TutorialNotesPosition + _tutorialStackOffset * i;
                note.transform.position = note.transform.position.With(x: position.x, y: position.y);
            }
        }

        private void PlaceInSlot(Transform obj, int index) {
            var slots = _table.ToolSlots;
            var lastSlot = slots.Length - 1;
            var overflow = Mathf.Max(0, index - lastSlot);

            var position = (Vector2) slots[Mathf.Min(index, lastSlot)].position + _slotOverflowOffset * overflow;
            obj.position = obj.position.With(x: position.x, y: position.y);
        }

        private void Update() {
            if (!_shiftRunning) {
                return;
            }

            _shiftElapsed = Mathf.Min(_shiftElapsed + Time.deltaTime, _gameSettings.ShiftDurationSeconds);
            UpdateClock();

            if (IsShiftOver) {
                _shiftRunning = false;
            }
        }

        private void OnDestroy() {
            _droppedSubscription?.Dispose();
            _bellSubscription?.Dispose();
        }

        private void UpdateClock() {
            var duration = _gameSettings.ShiftDurationSeconds;
            var progress = duration > 0f ? Mathf.Clamp01(_shiftElapsed / duration) : 1f;
            var shiftLength = _gameSettings.ShiftEnd - _gameSettings.ShiftStart;
            var time = _levelSettings.Date.Date + _gameSettings.ShiftStart +
                       TimeSpan.FromTicks((long) (shiftLength.Ticks * (double) progress));
            _clock.SetTime(time);
        }

        private void SetState(LevelState state) {
            _state = state;
        }

        private void OnBellRung() {
            switch (_state) {
                case LevelState.NotStarted:
                    _shiftRunning = true;
                    StartNextApplication();
                    break;
                case LevelState.AwaitingBell:
                    StartCoroutine(FinishApplication());
                    break;
            }
        }

        private void StartNextApplication() {
            _applicationIndex++;

            var artefactType = _rng.NextChoice(_levelSettings.Artefacts);

            var documentPrefabs = _levelSettings.Documents.Prepend<Document>(_gameSettings.Application).ToArray();
            var canFakeDocuments = documentPrefabs
                .SelectMany(document => document.Properties)
                .Any(property => property.CanBeFake(artefactType, _levelSettings));

            var isArtefactFake = ShouldCurrentBeFake && artefactType.CanBeFake &&
                                 (!canFakeDocuments || _rng.NextProbabilityCheck(_levelSettings.FakeArtefactNotDocumentsProbability));
            var areDocumentsFake = ShouldCurrentBeFake && !isArtefactFake && canFakeDocuments;

            var artefact = artefactType.Create(_rng, !isArtefactFake);
            artefact.transform.SetParent(_table.ObjectLayer, false);
            _tableDragController.Register(artefact.Draggable);
            _applicationObjects.Add(artefact.Draggable);

            foreach (var property in artefact.Properties) {
                property.TrySetFromArtefact(artefact, _levelSettings, true, _rng);
            }

            PlaceAroundCenter(artefact.Draggable);

            var application = CreateDocument(_gameSettings.Application, artefact);
            var documents = new List<Document> { application };
            foreach (var documentPrefab in _levelSettings.Documents) {
                documents.Add(CreateDocument(documentPrefab, artefact));
            }

            if (areDocumentsFake) {
                var properties = documents
                    .SelectMany(document => document.Properties)
                    .Where(property => property.CanBeFake(artefactType, _levelSettings))
                    .ToArray();
                var fakeProperty = _rng.NextChoice(properties);
                fakeProperty.TrySetFromArtefact(artefact, _levelSettings, false, _rng);
            }

            _applicationProperties.Clear();
            _applicationProperties.AddRange(artefact.Properties);
            _applicationProperties.AddRange(documents.SelectMany(document => document.Properties));
            _applicationProperties.Add(_clock.TimeProperty);

            _stampZone = application.StampZone;
            SetState(LevelState.ApplicationArriving);
            StartCoroutine(BringApplicationObjects());
        }

        private IEnumerator BringApplicationObjects() {
            var sequence = DOTween.Sequence().SetLink(gameObject);
            for (var i = 0; i < _applicationObjects.Count; i++) {
                var draggable = _applicationObjects[i];
                draggable.enabled = false;

                var target = (Vector2) draggable.transform.position;
                SetXY(draggable.transform, GetOffscreenPoint(draggable));
                sequence.Insert(i * _flyStagger,
                    MoveXY(draggable.transform, target, _flyInDuration).SetEase(Ease.OutCubic));
            }

            yield return sequence.WaitForCompletion();

            foreach (var draggable in _applicationObjects) {
                if (draggable != null) {
                    draggable.enabled = true;
                }
            }

            SetState(LevelState.AwaitingStamp);
        }

        private IEnumerator TakeApplicationObjects() {
            var sequence = DOTween.Sequence().SetLink(gameObject);
            for (var i = 0; i < _applicationObjects.Count; i++) {
                var draggable = _applicationObjects[i];
                if (draggable == null) {
                    continue;
                }

                draggable.enabled = false;
                sequence.Insert(i * _flyStagger,
                    MoveXY(draggable.transform, GetOffscreenPoint(draggable), _flyOutDuration).SetEase(Ease.InCubic));
            }

            yield return sequence.WaitForCompletion();
        }

        private Vector2 GetOffscreenPoint(Draggable draggable) {
            var topCenter = (Vector2) _gameCamera.Camera.ViewportToWorldPoint(new Vector3(0.5f, 1f, 0f));
            return topCenter + Vector2.up * (draggable.Collider.bounds.extents.y + _offscreenMargin);
        }

        private static Tween MoveXY(Transform target, Vector2 to, float duration) {
            return DOTween.To(() => (Vector2) target.position, value => SetXY(target, value), to, duration);
        }

        private static void SetXY(Transform target, Vector2 position) {
            target.position = new Vector3(position.x, position.y, target.position.z);
        }

        private T CreateDocument<T>(T prefab, Artefact artefact) where T : Document {
            var document = CreateTableObject(prefab);
            _applicationObjects.Add(document.Draggable);

            foreach (var property in document.Properties) {
                property.TrySetFromArtefact(artefact, _levelSettings, true, _rng);
            }

            PlaceAroundCenter(document.Draggable);
            return document;
        }

        private void PlaceAroundCenter(Draggable draggable) {
            Physics2D.SyncTransforms();

            var objectTransform = draggable.transform;
            var position = (Vector2) objectTransform.position;
            var bounds = draggable.Collider.bounds;
            var minOffset = (Vector2) bounds.min - position;
            var maxOffset = (Vector2) bounds.max - position;

            var rect = _table.Rect;
            var target = rect.center + new Vector2(
                _rng.NextFloat(-_spawnSpread.x, _spawnSpread.x),
                _rng.NextFloat(-_spawnSpread.y, _spawnSpread.y));
            target.x = ClampAxis(target.x, rect.xMin - minOffset.x, rect.xMax - maxOffset.x);
            target.y = ClampAxis(target.y, rect.yMin - minOffset.y, rect.yMax - maxOffset.y);

            objectTransform.position = objectTransform.position.With(x: target.x, y: target.y);
        }

        private static float ClampAxis(float value, float min, float max) {
            return min <= max ? Mathf.Clamp(value, min, max) : (min + max) / 2f;
        }

        private void OnDropped(Draggable draggable) {
            if (_state != LevelState.AwaitingStamp && _state != LevelState.AwaitingBell) {
                return;
            }

            var stamp = _stamps.FirstOrDefault(candidate => candidate.Draggable == draggable);
            if (stamp == null || !_stampZone.IsUnder(stamp)) {
                return;
            }

            _stampZone.PlaceMark(stamp);
            AudioController.Instance.Play(_stampTrack, _stampVolume);
            _approved = stamp.Approves;

            SetState(LevelState.AwaitingBell);
        }

        private IEnumerator FinishApplication() {
            SetState(LevelState.ApplicationLeaving);

            var correct = _scorer.ScoreDecision(_approved, _rules, _applicationProperties);
            _applicationProcessedEvent.Invoke(correct);

            if (_discrepancySearchModeController.ModeActive) {
                _discrepancySearchModeController.SetModeActive(false);
            }

            yield return TakeApplicationObjects();

            foreach (var draggable in _applicationObjects) {
                if (draggable != null) {
                    _tableDragController.Unregister(draggable);
                    Destroy(draggable.gameObject);
                }
            }

            _applicationObjects.Clear();
            _applicationProperties.Clear();
            _stampZone = null;

            if (IsShiftOver || _applicationIndex >= _levelSettings.NumberOfArtefacts - 1) {
                EndDay();
            } else {
                StartNextApplication();
            }
        }

        private void EndDay() {
            _shiftRunning = false;
            SetState(LevelState.Ended);
            var secondsLeft = Mathf.FloorToInt(Mathf.Max(0f, _gameSettings.ShiftDurationSeconds - _shiftElapsed));
            var timePoints = secondsLeft * _gameSettings.PointsPerSecondLeft;
            var dayPoints = _scorer.Score + timePoints;
            GameProgress.AddPoints(dayPoints);

            var hasNextDay = GameProgress.DayIndex < _gameSettings.Levels.Length - 1;
            _endDayScreen.Show(new EndDayScreen.Result {
                LevelName = _levelSettings.Name,
                HasNextDay = hasNextDay,
                Correct = _scorer.Correct,
                Wrong = _scorer.Wrong,
                DecisionPoints = _scorer.Score,
                SecondsLeft = secondsLeft,
                TimePoints = timePoints,
                DayPoints = dayPoints,
                TargetGrade = _levelSettings.TargetScore,
                TotalPoints = GameProgress.TotalPoints
            });
        }

        private T CreateTableObject<T>(T prefab) where T : MonoBehaviour, IDraggable {
            var obj = Instantiate(prefab, _table.ObjectLayer);
            _tableDragController.Register(obj.Draggable);
            return obj;
        }

        private enum LevelState {
            NotStarted,
            ApplicationArriving,
            AwaitingStamp,
            AwaitingBell,
            ApplicationLeaving,
            Ended
        }
    }
}
