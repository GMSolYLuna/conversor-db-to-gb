using EntityLayer;

namespace FrogGraphicEngine
{
    public class ItemMerged
    {
        public int[] data = { };
        public MergeEL merged;


        public ItemMerged(int[] data, MergeEL merged)
        {
            this.data = data;
            this.merged = merged;
        }
    }
}
