using System;
using _Game.Scripts.Data.DateTime;
using _Game.Scripts.Objects;
using UnityEngine;

namespace _Game.Scripts.Data {
    [CreateAssetMenu(fileName = nameof(LevelSettings), menuName = nameof(LevelSettings))]
    public class LevelSettings : ScriptableObject {
        [SerializeField] private string _name;
        public string Name => _name;

        [SerializeField] private SerializableDateTime _date;
        public System.DateTime Date => _date;

        [SerializeField] private int _numberOfArtefacts;
        public int NumberOfArtefacts => _numberOfArtefacts;

        [SerializeField, Range(0f, 1f)] private float _fakeProbability;
        public float FakeProbability => _fakeProbability;

        [SerializeField, Range(0f, 1f)] private float _fakeArtefactNotDocumentsProbability = 0.5f;
        public float FakeArtefactNotDocumentsProbability => _fakeArtefactNotDocumentsProbability;

        [SerializeField] private ArtefactTypeSettings[] _artefacts;
        public ArtefactTypeSettings[] Artefacts => _artefacts;

        [SerializeField] private RulePage[] _rulePages;
        public RulePage[] RulePages => _rulePages;

        [SerializeField] private int _targetScore = 3;
        public int TargetScore => _targetScore;

        [SerializeField] private Document[] _documents;
        public Document[] Documents => _documents;

        [SerializeField] private TutorialNote[] _tutorialNotes;
        public TutorialNote[] TutorialNotes => _tutorialNotes;

        [SerializeField] private Instrument[] _instruments;
        public Instrument[] Instruments => _instruments;
    }
}