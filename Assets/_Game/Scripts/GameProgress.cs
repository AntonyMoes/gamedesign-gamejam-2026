using UnityEngine;

namespace _Game.Scripts {
    public static class GameProgress {
        public static int DayIndex { get; private set; }

        public static void NextDay() {
            DayIndex++;
        }

        public static void StartOver() {
            DayIndex = 0;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetOnPlay() {
            DayIndex = 0;
        }
    }
}
