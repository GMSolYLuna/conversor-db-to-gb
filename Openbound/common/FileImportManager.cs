using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows;
namespace Openbound
{
    public class FileImportManager
    {

        /// <summary>
        /// Read a single image file
        /// </summary>
        /// <returns></returns>
        public static ImportedImage ReadSingleImage()
        {
            ImportedImage image = null;
            Thread t = new Thread(() =>
            {
                Console.WriteLine("Importing Images...");
                OpenFileDialog dialog = new OpenFileDialog();
                dialog.Multiselect = false;
                dialog.InitialDirectory = Parameters.OutputDirectory;
                dialog.Filter = "Image Files (png)|*.png;";
                dialog.ShowDialog();

                foreach (string str in dialog.FileNames)
                {
                    image = new ImportedImage(str);
                }
            });

            t.SetApartmentState(ApartmentState.STA);
            t.Start();

            while (t.IsAlive)
            {
                Thread.Sleep(50);
            }

            return image;
        }

        /// <summary>
        /// Returns the path of one .IMG file.
        /// </summary>
        /// <returns></returns>
        public static string ReadSingleIMGFile()
        {
            string importedImage = null;

            Thread t = new Thread(() =>
            {
                Console.WriteLine("Importing Images...");
                OpenFileDialog dialog = new OpenFileDialog();
                dialog.InitialDirectory = Parameters.OutputDirectory;
                dialog.Filter = "IMG Files (img)|*.img;";
                dialog.ShowDialog();

                importedImage = dialog.FileNames[0];
            });

            t.SetApartmentState(ApartmentState.STA);
            t.Start();

            while (t.IsAlive)
            {
                Thread.Sleep(50);
            }

            return importedImage;
        }

        /// <summary>
        /// Returns the path of all selected .IMG files.
        /// </summary>
        /// <returns></returns>
        public static List<string> ReadMultipleIMGFiles()
        {
            List<string> importedImageList = null;

            Thread t = new Thread(() =>
            {
                Console.WriteLine("Importing Images...");
                OpenFileDialog dialog = new OpenFileDialog();
                dialog.Multiselect = true;
                dialog.InitialDirectory = Parameters.OutputDirectory;
                dialog.Filter = "IMG Files (img)|*.img;";
                dialog.ShowDialog();

                importedImageList = dialog.FileNames.ToList();
            });

            t.SetApartmentState(ApartmentState.STA);
            t.Start();

            while (t.IsAlive)
            {
                Thread.Sleep(50);
            }

            return importedImageList;
        }

        /// <summary>
       
    }
}
