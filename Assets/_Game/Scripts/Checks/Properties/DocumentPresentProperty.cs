using _Game.Scripts.Objects;

namespace _Game.Scripts.Checks.Properties {
    public class DocumentPresentProperty : CheckableProperty {
        public Document[] PresentDocuments { get; private set; }

        public void Set(Document[] presentDocuments) {
            PresentDocuments = presentDocuments;
        }
    }
}