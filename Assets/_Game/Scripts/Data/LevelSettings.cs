using System;
using _Game.Scripts.Data.DateTime;
using _Game.Scripts.Objects;
using UnityEngine;
using Application = _Game.Scripts.Objects.Application;

namespace _Game.Scripts.Data {
    [CreateAssetMenu(fileName = nameof(LevelSettings), menuName = nameof(LevelSettings))]
    public class LevelSettings : ScriptableObject {
        [SerializeField] private string _name;
        public string Name => _name;

        [SerializeField] private SerializableDateTime _date;
        public System.DateTime Date => _date;

        [SerializeField] private int _numberOfArtefacts;
        public int NumberOfArtefacts => _numberOfArtefacts;

        [SerializeField] private float _fakeProbability;
        public float FakeProbability => _fakeProbability;

        [SerializeField] private ArtefactTypeSettings[] _artefacts;
        public ArtefactTypeSettings[] Artefacts => _artefacts;

        [SerializeField] private RulePage[] _rulePages;
        public RulePage[] RulePages => _rulePages;

        [SerializeField] private Application _application;
        public Application Application => _application;

        [SerializeField] private Document[] _documents;
        public Document[] Documents => _documents;
    }
}