namespace _Game.Scripts.Objects {
    public class Ring : Artefact {
        public SignetForm Signet;
        public EngravingType Engraving;

        public enum SignetForm {
            Square,
            Rectangle,
            Triangle,
            Circle
        }

        public enum EngravingType {
            No,
            Yes
        }
    }
}