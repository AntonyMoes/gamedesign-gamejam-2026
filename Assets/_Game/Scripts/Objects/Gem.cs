namespace _Game.Scripts.Objects {
    public class Gem : Artefact {
        public GemColor Color;
        public GemShape Shape;
        public GemSound Sound;

        public enum GemColor {
            Red,
            Green,
            Blue
        }

        public enum GemShape {
            Square,
            Circle
        }

        public enum GemSound {
            Sharp,
            Dull
        }
    }
}