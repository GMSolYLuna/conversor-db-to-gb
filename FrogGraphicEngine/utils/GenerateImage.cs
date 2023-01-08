using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;

namespace FrogGraphicEngine.utils
{
    public class GenerateImage
    {
        public static async Task<Bitmap> handle(List<ItemMerged> items)
        {
            int width = GetMaxWidth.handle(items);
            int height = GetMaxHeight.handle(items);

            return await handle(items, width, height);
        }

        public static async Task<Bitmap> handle(List<ItemMerged> items, int width, int height)
        {
            Bitmap image = new Bitmap(width, height);

            int w = 0;

            await Task.Run(() =>
            {
                foreach (ItemMerged item in items)
                {
                    Graphics g = Graphics.FromImage(image);
                    g.DrawImage(item.merged.Image, new Point(w, 0));
                    w += item.merged.Image.Width + 1;
                }
            });

            return image;
        }
    }
}
