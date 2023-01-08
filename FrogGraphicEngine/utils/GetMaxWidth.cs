using System.Collections.Generic;

namespace FrogGraphicEngine.utils
{
    public class GetMaxWidth
    {
        public static int handle(List<ItemMerged> items)
        {
            int result = 0;
            foreach (ItemMerged item in items)
            {
                result += item.data[0] + 1;
            }

            return result;
        }
    }
}
