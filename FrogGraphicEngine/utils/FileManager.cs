using System.IO;

namespace FrogGraphicEngine.utils
{
    public class FileManager
    {
        public string filename = "";
        public string filenameWithOutExtension = "";
        public string filenameEffect = "";
        public string filenameEffectWithOutExtension = "";
        public string directoryNormal = "";
        public string directoryEffect = "";

        public FileManager(string filename, string directory = "")
        {
            this.filename = Path.GetFileName(filename).ToLower();
            this.filenameWithOutExtension = filename.Replace(".img", "");
            this.filenameEffectWithOutExtension = filename + "l";
            this.filenameEffect = filename + ".img";
            this.directoryNormal = Path.Combine(directory, filename);
            this.directoryEffect = Path.Combine(directory, filenameEffect);
        }
    }
}
