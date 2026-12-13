namespace _Game.Scripts.Objects {
    public class Skull : Artefact {
        public SkullJaw Jaw;
        public SkullStitches Stitches;
        public UltraVioletColor UVColor;

        public enum SkullJaw {
            Present,
            Missing
        }

        public enum SkullStitches {
            Present,
            Missing
        }

        public enum UltraVioletColor {
            None,
            Blue,
            Green
        }
    }
}