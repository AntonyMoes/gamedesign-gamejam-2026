using System;
using _Game.Scripts.Data.DateTime;
using UnityEngine;
using Application = _Game.Scripts.Objects.Application;

namespace _Game.Scripts.Data {
    [CreateAssetMenu(fileName = nameof(GameSettings), menuName = nameof(GameSettings))]
    public class GameSettings : ScriptableObject {
        [SerializeField] private Application _application;
        public Application Application => _application;

        [SerializeField] private LevelSettings[] _levels;
        public LevelSettings[] Levels => _levels;
        [SerializeField] private SerializableTimeSpan _shiftStart;
        public TimeSpan ShiftStart => _shiftStart;

        [SerializeField] private SerializableTimeSpan _shiftEnd;
        public TimeSpan ShiftEnd => _shiftEnd;

        [SerializeField] private float _shiftDurationSeconds = 180f;
        public float ShiftDurationSeconds => _shiftDurationSeconds;

        [SerializeField] private int _correctDecisionPoints = 100;
        public int CorrectDecisionPoints => _correctDecisionPoints;

        [SerializeField] private int _wrongDecisionPoints = -85;
        public int WrongDecisionPoints => _wrongDecisionPoints;

        [SerializeField] private int _pointsPerSecondLeft = 1;
        public int PointsPerSecondLeft => _pointsPerSecondLeft;
    }
}
