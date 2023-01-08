using System.Collections.Generic;
using System.Threading.Tasks;

namespace FrogGraphicEngine.utils
{
    public class GetAnimation
    {
        public static async Task<List<int[]>> handle(List<ItemMerged> items)
        {
            List<int[]> animation = new List<int[]>();

            await Task.Run(() =>
            {
                int maxW = 0;
                int maxH = 0;

                foreach (ItemMerged item in items)
                {
                    animation.Add(item.data);
                    maxW += item.data[0] + 1;
                    maxH = item.data[1] > maxH ? item.data[1] : maxH;
                }
            });
            return animation;
        }
    }
}
