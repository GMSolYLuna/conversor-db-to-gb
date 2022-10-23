using System;
using System.Windows.Forms;
using Presentation.protocols;
using System.IO;

namespace Presentation.controllers
{
    public class GetPathFileController
    {

        public static string extension = ".img";

        public static ResponseGetPathFileController handle()
        {
            ResponseGetPathFileController response = new ResponseGetPathFileController();
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "All Files (*.*)|*.*";
            openFileDialog.FilterIndex = 1;

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string filepath = openFileDialog.FileName;
                string filename = Path.GetFileNameWithoutExtension(filepath);

                response.originalPath = openFileDialog.FileName;
                response.filename = filename;
                response.filenameWithExtension = filename + GetPathFileController.extension;

                int startPositionRemove = filepath.IndexOf(filename);
                response.mainPath = filepath.Remove(startPositionRemove);
            }
            
            return response;
        }
    }
}
