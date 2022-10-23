namespace Presentation.protocols
{
    public class ResponseGetPathFileController
    {
        public string originalPath;
        public string filename;
        public string filenameWithExtension;
        public string mainPath;

        public ResponseGetPathFileController(string originalPath, string filename, string filenameWithExtension, string mainPath)
        {
            this.originalPath = originalPath;
            this.filename = filename;
            this.filenameWithExtension = filenameWithExtension;
            this.mainPath = mainPath;
        }

        public ResponseGetPathFileController()
        {

        }
    }
}
