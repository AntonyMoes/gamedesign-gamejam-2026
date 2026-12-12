using System;
using TMPro;
using UnityEngine;

namespace _Game.Scripts.Checks.Properties {
    public class CurrentDateTimeProperty : CheckableProperty {
        [SerializeField] TextMeshProUGUI _dateTime;

        public DateTime Time { get; private set; }

        public void SetTime(DateTime dateTime) {
            Time = dateTime;
            _dateTime.text = $"{Time:HH:mm dd.MM.yyyy}";
        }
    }
}