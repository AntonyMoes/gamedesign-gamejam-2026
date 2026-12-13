using System;
using _Game.Scripts.Checks.Properties;
using UnityEngine;

namespace _Game.Scripts.Objects {
    public class Clock : MonoBehaviour {
        [SerializeField] private CurrentDateTimeProperty _timeProperty;
        public CurrentDateTimeProperty TimeProperty => _timeProperty;

        public void SetTime(DateTime time) {
            _timeProperty.SetTime(time);
        }
    }
}