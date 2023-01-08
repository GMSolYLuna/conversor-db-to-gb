using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Openbound;
using EntityLayer;
using EntityBusiness;
using Newtonsoft;
using System.Text;
using System.Drawing.Imaging;

namespace FrogGraphicEngine
{
    public partial class Form1 : Form
    {
        public static string filename = "";
        private List<ImportedImage> importedImagesNormal;
        private List<ImportedImage> importedImagesL;
        public Form1()
        {
            InitializeComponent();
            LoadLineProcess();
            importedImagesNormal = new List<ImportedImage>();
            importedImagesL = new List<ImportedImage>();
        }

        private void pHeader_Paint(object sender, PaintEventArgs e)
        {

        }
        private void LoadLineProcess()
        {
            // process 1
            // x
            pX1.Width = pProcess1.Width;
            pX1.Height = 1;
            Point pointPX1 = new Point(0, pProcess1.Height / 2);
            pX1.Location = pointPX1;
            // y
            pY1.Width = 1;
            pY1.Height = pProcess1.Height;
            Point pointPY1 = new Point(pProcess1.Width / 2, 0);
            pY1.Location = pointPY1;

            // process 1
            // x
            pX2.Width = pProcess2.Width;
            pX2.Height = 1;
            Point pointPX2 = new Point(0, pProcess2.Height / 2);
            pX2.Location = pointPX2;
            // y
            pY2.Width = 1;
            pY2.Height = pProcess2.Height;
            Point pointPY2 = new Point(pProcess2.Width / 2, 0);
            pY2.Location = pointPY2;

            // process 1
            // x
            pX3.Width = pProcess3.Width;
            pX3.Height = 1;
            Point pointPX3 = new Point(0, pProcess3.Height / 2);
            pX3.Location = pointPX3;
            // y
            pY3.Width = 1;
            pY3.Height = pProcess3.Height;
            Point pointPY3 = new Point(pProcess3.Width / 2, 0);
            pY3.Location = pointPY3;
        }
        private static string pathNormalToL(string path)
        {
            string pathL = path.Replace(".img", "l.img");
            return pathL;
        }
        private static bool VerifyImageL(string path)
        {
            bool exist = File.Exists(path);
            return exist;
        }
        private void btnImportIMG_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "IMG File (*.img)|*.img";
            openFileDialog.FilterIndex = 1;
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string path = openFileDialog.FileName;
                txtPathFile.Text = path;

                importedImagesNormal = IMGCracker.ExportIMGData(path);

                filenameAvatar.Text = Path.GetFileName(path).Replace(".img", "");

                string pathL = pathNormalToL(path);
                if (VerifyImageL(pathL))
                {
                    importedImagesL = IMGCracker.ExportIMGData(pathL);
                }
                else
                {
                    importedImagesL = new List<ImportedImage>();
                }
                ListFrames();
            }
        }
        private bool ExistIMGL()
        {
            bool exist;
            if (importedImagesNormal.Count > 0 && importedImagesL.Count == 0)
            {
                // false only normal image
                exist = false;
            }
            else
            {
                // true exist img normal with img L
                exist = true;
            }
            return exist;
            
        }
        private void ListFrames()
        {
            // count of frames
            int count = importedImagesNormal.Count;
            lstFrames.Items.Clear();
            for (int i = 0; i < count; i++)
            {
                lstFrames.Items.Add(i);
            }
        }
        private Point PointZeroP1()
        {
            int x = pProcess1.Width / 2;
            int y = pProcess1.Height / 2;
            Point point = new Point(x, y);
            return point;
        }
        private Point PointZeroP2()
        {
            int x = pProcess2.Width / 2;
            int y = pProcess2.Height / 2;
            Point point = new Point(x, y);
            return point;
        }
        private Point PointZeroP3()
        {
            int x = pProcess3.Width / 2;
            int y = pProcess3.Height / 2;
            Point point = new Point(x, y);
            return point;
        }
        private Point CalculatePoint(Point pointZero, (int, int) pivot)
        {
            int x = pointZero.X + pivot.Item1;
            int y = pointZero.Y + pivot.Item2;
            Point point = new Point(x, y);
            return point;
        }
        private void lstFrames_SelectedIndexChanged(object sender, EventArgs e)
        {
            int index = lstFrames.SelectedIndex;

            ImportedImage importedImageNormal = importedImagesNormal[index];
            picturePositionedFirst.Image = importedImageNormal.BitmapImage;
            picturePositionedFirst.Size = importedImageNormal.BitmapImage.Size;
            picturePositionedFirst.Location = CalculatePoint(PointZeroP1(), importedImageNormal.Pivot);

            if (index <= (importedImagesL.Count - 1))
            {
                ImportedImage importedImageL = importedImagesL[index];
                picturePositionedSecond.Image = importedImageL.BitmapImage;
                picturePositionedSecond.Size = importedImageL.BitmapImage.Size;
                picturePositionedSecond.Location = CalculatePoint(PointZeroP1(), importedImageL.Pivot);
                SetImageFigure(importedImageNormal, importedImageL);
            }
            else
            {
                SetImageFigure(importedImageNormal, importedImageNormal);
            }
        }
        
        private Size calculateSize(int wl, int wr, int hu, int hd)
        {
            int w = wl + wr;
            int h = hu + hd;
            Size size = new Size(w, h);
            return size;
        }
        private int CalculateWLeft(int px)
        {
            int wl = 0 + px;
            wl *= -1;
            return wl;
        }
        private int CalculateWRight(int px, int w)
        {
            int wr = w + px;
            wr *= -1;
            return wr;
        }
        private int CalculateHUp(int py)
        {
            int hu = 0 + py;
            hu *= -1;
            return hu;
        }
        private int CalculateHDown(int py, int h)
        {
            int hd = h + py;
            hd *= -1;
            return hd;
        }
        private void SetTextValueFirstGraphic(Bitmap image, (int, int) pivot)
        {
            txtGraphicFW.Text = image.Width.ToString();
            txtGraphicFH.Text = image.Height.ToString();
            txtGraphicFPX.Text = pivot.Item1.ToString();
            txtGraphicFPY.Text = pivot.Item2.ToString();
        }
        private void SetTextValueSecondtGraphic(Bitmap image, (int, int) pivot)
        {
            txtGraphicSW.Text = image.Width.ToString();
            txtGraphicSH.Text = image.Height.ToString();
            txtGraphicSPX.Text = pivot.Item1.ToString();
            txtGraphicSPY.Text = pivot.Item2.ToString();
        }
        private void SetTextValueMergeMax(int mwl, int mwr, int mhu, int mhd, Point position, int rr1, int rr2)
        {
            txtMergeMWL.Text = mwl.ToString();
            txtMergeMWR.Text = mwr.ToString();
            txtMergeMHU.Text = mhu.ToString();
            txtMergeMHD.Text = mhd.ToString();
            txtMergeW.Text = (mwl + mwr).ToString();
            txtMergeH.Text = (mhu + mhd).ToString();
            txtMergePX.Text = position.X.ToString();
            txtMergePY.Text = position.Y.ToString();
            txtMergeR1.Text = rr1.ToString();
            txtMergeR2.Text = rr2.ToString();
        }
        private int calculateWL(ImportedImage firstImage, ImportedImage secondImage)
        {
            int WL = 0;
            WL = 
                CalculateWLeft(firstImage.Pivot.Item1) > WL ? 
                CalculateWLeft(firstImage.Pivot.Item1) : WL;
            WL = 
                CalculateWLeft(secondImage.Pivot.Item1) > WL ? 
                CalculateWLeft(secondImage.Pivot.Item1) : WL;
            return WL;
        }
        private int calculateWR(ImportedImage firstImage, ImportedImage secondImage)
        {
            int WR = 0;
            WR = 
                CalculateWRight(firstImage.Pivot.Item1, firstImage.BitmapImage.Width) < WR ?
                CalculateWRight(firstImage.Pivot.Item1, firstImage.BitmapImage.Width) : WR;
            WR = 
                CalculateWRight(secondImage.Pivot.Item1, secondImage.BitmapImage.Width) < WR ?
                CalculateWRight(secondImage.Pivot.Item1, secondImage.BitmapImage.Width) : WR;
            WR *= -1;
            return WR;
        }
        private int calculateHU(ImportedImage firstImage, ImportedImage secondImage)
        {
            int HU = 0;
            HU = 
                CalculateHUp(firstImage.Pivot.Item2) > HU ? 
                CalculateHUp(firstImage.Pivot.Item2) : HU;
            HU = 
                CalculateHUp(secondImage.Pivot.Item2) > HU ? 
                CalculateHUp(secondImage.Pivot.Item2) : HU;
            return HU;
        }
        private int calculateHD(ImportedImage firstImage, ImportedImage secondImage)
        {
            int HD = 0;
            HD = 
                CalculateHDown(firstImage.Pivot.Item2, firstImage.BitmapImage.Height) < HD ?
                CalculateHDown(firstImage.Pivot.Item2, firstImage.BitmapImage.Height) : HD;
            HD = 
                CalculateHDown(secondImage.Pivot.Item2, secondImage.BitmapImage.Height) < HD ?
                CalculateHDown(secondImage.Pivot.Item2, secondImage.BitmapImage.Height) : HD;
            HD *= -1;
            return HD;
        }
        private void SetImageFigure(ImportedImage importedImageNormal, ImportedImage importedImageL)
        {
            MergeEB mergeEB = new MergeEB();
            MergeEL mergeEL = new MergeEL(importedImageNormal, importedImageL);
            mergeEL = mergeEB.Blend(mergeEL, 0);
            
            // Set text box with values of firstfigure and secondfigure
            SetTextValueFirstGraphic(importedImageNormal.BitmapImage, importedImageNormal.Pivot);
            SetTextValueSecondtGraphic(importedImageL.BitmapImage, importedImageL.Pivot);

            // resize figure first on process 2
            pFigureFirst.Size = importedImageNormal.BitmapImage.Size;
            pFigureFirst.Location = picturePositionedFirst.Location;

            // resize figure second on process 2
            pFigureSecond.Size = importedImageL.BitmapImage.Size;
            pFigureSecond.Location = picturePositionedSecond.Location;

            // calculate maximum of width left and right 
            int WL = calculateWL(importedImageNormal, importedImageL);
            int WR = calculateWR(importedImageNormal, importedImageL);
            
            // calculate maximum of height up and down
            int HU = calculateHU(importedImageNormal, importedImageL);
            int HD = calculateHD(importedImageNormal, importedImageL);

            // calculate point of merge
            Point pointMerge = CalculatePoint(PointZeroP2(), (WL * -1, HU * -1));

            // size of merge
            int w = WL + WR;
            int h = HU + HD;
            
            // set value to figure merge
            pFigureMerge.Width = WL + WR;
            pFigureMerge.Height = HU + HD;
            pFigureMerge.Location = CalculatePoint(PointZeroP2(), (WL*-1, HU*-1));

            // generate image and set!
            pictureMerge.Size = new Size(w, h);
            pictureMerge.Image = mergeEL.Image;//generateMergeImage(w, h, importedImageNormal, importedImageL, WL, HU);
            pictureMerge.Location = pointMerge;

            /// set text with values of merge generated!
            /// rr generate
            int rr1 = importedImageNormal.RiderOffset.Item1 + (WL + importedImageNormal.Pivot.Item1);
            int rr2 = importedImageNormal.RiderOffset.Item2 + (HU + importedImageNormal.Pivot.Item2);
            SetTextValueMergeMax(WL, WR, HU, HD, pointMerge, rr1, rr2);
        }
        private Bitmap generateMergeImage(int w, int h, ImportedImage firstImage, ImportedImage secondImage, int WL, int HU)
        {

            Point pointFI = new Point((WL + firstImage.Pivot.Item1), (HU + firstImage.Pivot.Item2));
            Point pointSI = new Point(WL + secondImage.Pivot.Item1,HU + secondImage.Pivot.Item2);

            Bitmap outputImage = new Bitmap(w, h, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
            using (Graphics graphics = Graphics.FromImage(outputImage))
            {
                graphics.DrawImage(
                    firstImage.BitmapImage, 
                    new Rectangle(pointFI, firstImage.BitmapImage.Size),
                    new Rectangle(new Point(), firstImage.BitmapImage.Size),
                    GraphicsUnit.Pixel);
                graphics.DrawImage(
                    secondImage.BitmapImage,
                    new Rectangle(pointSI, secondImage.BitmapImage.Size),
                    new Rectangle(new Point(), secondImage.BitmapImage.Size),
                    GraphicsUnit.Pixel);
            }
            return outputImage;
        }
        private void textBox12_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label37_Click(object sender, EventArgs e)
        {

        }

        private void btnExportImported_Click(object sender, EventArgs e)
        {
            int limit = this.importedImagesNormal.Count;

            btnExportImported.Enabled = false;

            List<ItemMerged> items = new List<ItemMerged>();

            for(int i = 0; i < limit; i++)
            {
                int index = i;

                ImportedImage importedImageNormal = importedImagesNormal[index];

                ItemMerged itemMerged;

                if (index <= (importedImagesL.Count - 1))
                {
                    ImportedImage importedImageL = importedImagesL[index];
                    itemMerged = exportImageMerged(importedImageNormal, importedImageL);

                }
                else
                {
                    itemMerged = exportImageMerged(importedImageNormal, importedImageNormal);
                }

                items.Add(itemMerged);
            }

            List<int[]> animation = new List<int[]>();

            int maxW = 0;
            int maxH = 0;

            foreach(ItemMerged item in items)
            {
                animation.Add(item.data);
                maxW += item.data[0] + 1;
                maxH = item.data[1] > maxH ? item.data[1] : maxH;
            }

            Bitmap finalImage = new Bitmap(maxW, maxH);

            int pointerW = 0;

            foreach(ItemMerged item in items)
            {
                Graphics g = Graphics.FromImage(finalImage);
                g.DrawImage(item.merged.Image, new Point(pointerW, 0));
                pointerW += item.merged.Image.Width + 1;
            }

            int width = Convert.ToInt32(finalImage.Width);
            int height = Convert.ToInt32(finalImage.Height);

            string baseDir = AppDomain.CurrentDomain.BaseDirectory + "Output";

            string startupPath = System.IO.Directory.GetCurrentDirectory();

            finalImage.Save(System.IO.Path.Combine(baseDir, filenameAvatar.Text + ".png"), ImageFormat.Png);

            File.WriteAllText(System.IO.Path.Combine(baseDir, filenameAvatar.Text + ".json"), Newtonsoft.Json.JsonConvert.SerializeObject(animation));


            btnExportImported.Enabled = true;
        }

        private ItemMerged exportImageMerged(ImportedImage importedImageNormal, ImportedImage importedImageL)
        {
            MergeEB mergeEB = new MergeEB();
            MergeEL mergeEL = new MergeEL(importedImageNormal, importedImageL);
            mergeEL = mergeEB.Blend(mergeEL, 0);

            // calculate maximum of width left and right 
            int WL = calculateWL(importedImageNormal, importedImageL);
            int WR = calculateWR(importedImageNormal, importedImageL);
            
            // calculate maximum of height up and down
            int HU = calculateHU(importedImageNormal, importedImageL);
            int HD = calculateHD(importedImageNormal, importedImageL);

            // calculate point of merge
            Point pointMerge = CalculatePoint(PointZeroP2(), (WL * -1, HU * -1));

            // size of merge
            int w = WL + WR;
            int h = HU + HD;

            /// set text with values of merge generated!
            /// rr generate
            int rr1 = importedImageNormal.RiderOffset.Item1 + (WL + importedImageNormal.Pivot.Item1);
            int rr2 = importedImageNormal.RiderOffset.Item2 + (HU + importedImageNormal.Pivot.Item2);


            int FinalSizeW = WL + WR;
            int FinalSizeH = HU + HD;
            int MaxiumSizeWidthLeft = WL;
            int MaxiumSizeHeightUp = HU;

            // SetTextValueMergeMax(WL, WR, HU, HD, pointMerge, rr1, rr2);

            //private void SetTextValueMergeMax(int mwl, int mwr, int mhu, int mhd, Point position, int rr1, int rr2)
            //{
            //    txtMergeMWL.Text = mwl.ToString();
            //    txtMergeMWR.Text = mwr.ToString();
            //    txtMergeMHU.Text = mhu.ToString();
            //    txtMergeMHD.Text = mhd.ToString();
            //    txtMergeW.Text = (mwl + mwr).ToString();
            //    txtMergeH.Text = (mhu + mhd).ToString();
            //    txtMergePX.Text = position.X.ToString();
            //    txtMergePY.Text = position.Y.ToString();
            //    txtMergeR1.Text = rr1.ToString();
            //    txtMergeR2.Text = rr2.ToString();
            //}

            int[] data = { FinalSizeW, FinalSizeH, MaxiumSizeWidthLeft, MaxiumSizeHeightUp };

            ItemMerged itemMerged = new ItemMerged(data, mergeEL);

            return itemMerged;
        }
    }
}
