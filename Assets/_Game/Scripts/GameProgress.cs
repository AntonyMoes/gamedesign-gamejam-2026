using UnityEngine;

namespace _Game.Scripts {
    public static class GameProgress {
        public static int DayIndex { get; private set; }
        public static int TotalPoints { get; private set; }
        public static bool GameStarted { get; private set; }

        public static void MarkGameStarted() {
            GameStarted = true;
        }

        public static void AddPoints(int points) {
            TotalPoints += points;
        }

        public static void NextDay() {
            DayIndex++;
        }

        public static void StartOver() {
            DayIndex = 0;
            TotalPoints = 0;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetOnPlay() {
            StartOver();
            GameStarted = false;
        }
    }
}
