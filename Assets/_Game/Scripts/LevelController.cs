using System;
using System.Collections.Generic;
using System.Linq;
using _Game.Scripts.Data;
using _Game.Scripts.Drag;
using _Game.Scripts.Objects;
using GeneralUtils;
using UnityEngine;
using Object = UnityEngine.Object;

namespace _Game.Scripts {
    public class LevelController : MonoBehaviour {
        [SerializeField] private Table _table;
        [SerializeField] private RuleBook _bookPrefab;
        [SerializeField] private TableDragController _tableDragController;
        [SerializeField] private DiscrepancySearchModeController _discrepancySearchModeController;
        [SerializeField] private Clock _clock;

        [SerializeField] private float _fakeArtefactNotDocumentsProbability = 0.5f;

        private RuleBook _book;
        private Rng _rng;
        private LevelSettings _levelSettings;

        public void StartLevel(LevelSettings levelSettings) {
            _rng = new Rng((int) DateTime.Now.Ticks);
            _levelSettings = levelSettings;

            _book = CreateTableObject(_bookPrefab);
            _book.transform.position = _table.BookPosition;
            _book.SetPages(_levelSettings.RulePages);

            _discrepancySearchModeController.SetRules(_book.Rules.ToArray());

            _clock.SetTime(_levelSettings.Date); // TODO update time, use it

            StartNextApplication();
        }

        public void StartNextApplication() {
            var isFake = _rng.NextProbabilityCheck(_levelSettings.FakeProbability);

            // TODO var artefactType = _rng.NextChoice(_levelSettings.Artefacts);
            var artefactType = _levelSettings.Artefacts[0]; // TODO remove
            
            var isArtefactFake = isFake && artefactType.CanBeFake && _rng.NextProbabilityCheck(_fakeArtefactNotDocumentsProbability);
            var areDocumentsFake = isFake && !isArtefactFake;

            var artefact = artefactType.Create(_rng, !isArtefactFake);
            artefact.transform.SetParent(_table.ObjectLayer, false);
            _tableDragController.Register(artefact.Draggable);

            foreach (var property in artefact.Properties) {
                property.TrySetFromArtefact(artefact, _levelSettings, true, _rng);
            }

            var documents = new List<Document>();
            foreach (var documentPrefab in _levelSettings.Documents) {
                var document = CreateTableObject(documentPrefab);
                // todo random position in zone

                foreach (var property in document.Properties) {
                    property.TrySetFromArtefact(artefact, _levelSettings, true, _rng);
                }
                documents.Add(document);
            }

            if (areDocumentsFake) {
                var properties = documents.SelectMany(document => document.Properties).ToArray();
                var fakeProperty = _rng.NextChoice(properties);
                fakeProperty.TrySetFromArtefact(artefact, _levelSettings, false, _rng);
            }

            // TODO end round conditions
        }

        private T CreateTableObject<T>(T prefab) where T : MonoBehaviour, IDraggable {
            var obj = Instantiate(prefab, _table.ObjectLayer);
            _tableDragController.Register(obj.Draggable);
            return obj;
        }

        private void DestroyTableObject<T>(T obj) where T : MonoBehaviour, IDraggable {
            _tableDragController.Unregister(obj.Draggable);
            Destroy(obj.gameObject);
        }
    }
}