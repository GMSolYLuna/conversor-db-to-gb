using System.Collections.Generic;

namespace FrogGraphicEngine.utils
{
    public class GetMaxHeight
    {
        public static int handle(List<ItemMerged> items)
        {
            int result = 0;
            foreach (ItemMerged item in items)
            {
                result = item.data[1] > result ? item.data[1] : result;
            }

            return result;
        }
    }
}
