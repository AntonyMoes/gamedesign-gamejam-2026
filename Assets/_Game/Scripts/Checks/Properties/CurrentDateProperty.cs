using System;
using _Game.Scripts.Data;
using _Game.Scripts.Objects;
using GeneralUtils;
using TMPro;
using UnityEngine;

namespace _Game.Scripts.Checks.Properties {
    public class CurrentDateProperty : CheckableProperty {
        [SerializeField] TextMeshProUGUI _date;

        public DateTime Date { get; private set; }

        public void SetDate(DateTime date) {
            Date = date;
            _date.text = date.ToShortDateString();
        }

        public override bool CanBeFake(ArtefactTypeSettings artefactType, LevelSettings levelSettings) => true;

        public override void TrySetFromArtefact(Artefact artefact, LevelSettings levelSettings, bool correct, Rng rng) {
            if (correct) {
                Date = levelSettings.Date;
            } else {
                Date = levelSettings.Date + TimeSpan.FromDays(rng.NextInt(-3, 3));
            }

            _date.text = $"Дата: {Date:dd.MM.yyyy}";
        }
    }
}