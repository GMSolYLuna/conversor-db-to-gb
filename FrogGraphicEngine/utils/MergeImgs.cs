using EntityBusiness;
using EntityLayer;
using Openbound;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FrogGraphicEngine.utils
{
    public class MergeImgs
    {
        public static async Task<List<ItemMerged>> handle(List<ImportedImage> normal, List<ImportedImage> effect)
        {
            int frames = normal.Count;

            List<ItemMerged> items = new List<ItemMerged>();

            await Task.Run(() =>
            {


                for (int i = 0; i < frames; i++)
                {
                    int index = i;

                    ImportedImage importedImageNormal = normal[index];

                    ItemMerged itemMerged;

                    if (index <= (effect.Count - 1))
                    {
                        ImportedImage importedImageL = effect[index];
                        itemMerged = Combine(importedImageNormal, importedImageL);

                    }
                    else
                    {
                        itemMerged = Combine(importedImageNormal, importedImageNormal);
                    }

                    items.Add(itemMerged);
                }
            });

            return items;
        }

        public static ItemMerged Combine(ImportedImage normal, ImportedImage effect)
        {
            MergeEB mergeEB = new MergeEB();
            MergeEL mergeEL = new MergeEL(normal, effect);
            mergeEL = mergeEB.Blend(mergeEL, 0);

            int widthLeft = calculateWidthLeft(normal, effect);
            int widthRight = calculateWidthRight(normal, effect);

            int heightUp = calculateHeightUp(normal, effect);
            int heightDown = calculateHeightDown(normal, effect);

            int FinalSizeW = widthLeft + widthRight;
            int FinalSizeH = heightUp + heightDown;
            int MaxiumSizeWidthLeft = widthLeft;
            int MaxiumSizeHeightUp = heightUp;

            int[] data = { FinalSizeW, FinalSizeH, MaxiumSizeWidthLeft, MaxiumSizeHeightUp };

            ItemMerged itemMerged = new ItemMerged(data, mergeEL);

            return itemMerged;
        }

        public static int calculateHeightDown(ImportedImage normal, ImportedImage effect)
        {
            int HD = 0;
            HD =
                calculateHeightDown(normal.Pivot.Item2, normal.BitmapImage.Height) < HD ?
                calculateHeightDown(normal.Pivot.Item2, normal.BitmapImage.Height) : HD;
            HD =
                calculateHeightDown(effect.Pivot.Item2, effect.BitmapImage.Height) < HD ?
                calculateHeightDown(effect.Pivot.Item2, effect.BitmapImage.Height) : HD;
            HD *= -1;
            return HD;
        }

        public static int calculateHeightDown(int py, int h)
        {
            int hd = h + py;
            hd *= -1;
            return hd;
        }

        public static int calculateHeightUp(ImportedImage normal, ImportedImage effect)
        {
            int HU = 0;
            HU =
                calculateHeightUp(normal.Pivot.Item2) > HU ?
                calculateHeightUp(normal.Pivot.Item2) : HU;
            HU =
                calculateHeightUp(effect.Pivot.Item2) > HU ?
                calculateHeightUp(effect.Pivot.Item2) : HU;
            return HU;
        }

        public static int calculateHeightUp(int a)
        {
            int hu = 0 + a;
            hu *= -1;
            return hu;
        }

        public static int calculateWidthLeft(ImportedImage normal, ImportedImage effect)
        {
            int WL = 0;
            WL =
                calculateWidthLeft(normal.Pivot.Item1) > WL ?
                calculateWidthLeft(normal.Pivot.Item1) : WL;
            WL =
                calculateWidthLeft(effect.Pivot.Item1) > WL ?
                calculateWidthLeft(effect.Pivot.Item1) : WL;
            return WL;
        }

        public static int calculateWidthLeft(int a)
        {
            int result = 0 + a;
            result *= -1;
            return result;
        }

        public static int calculateWidthRight(ImportedImage normal, ImportedImage effect)
        {
            int WR = 0;
            WR =
                calculateWidthRight(normal.Pivot.Item1, normal.BitmapImage.Width) < WR ?
                calculateWidthRight(normal.Pivot.Item1, normal.BitmapImage.Width) : WR;
            WR =
                calculateWidthRight(effect.Pivot.Item1, effect.BitmapImage.Width) < WR ?
                calculateWidthRight(effect.Pivot.Item1, effect.BitmapImage.Width) : WR;
            WR *= -1;
            return WR;
        }

        public static int calculateWidthRight(int px, int w)
        {
            int wr = w + px;
            wr *= -1;
            return wr;
        }
    }
}
