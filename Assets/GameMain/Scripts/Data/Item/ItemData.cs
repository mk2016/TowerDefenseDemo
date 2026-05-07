namespace Flower.Data
{
    public sealed class ItemData
    {
        private DRItem dRItem;
        private DRAssetsPath dRAssetsPath;
        private ItemGroupData itemGroupData;

        public int Id => dRItem.Id;

        public string Name => dRItem.Name;

        public string AssetPath => dRAssetsPath.AssetPath;

        public ItemGroupData ItemGroupData => itemGroupData;

        public ItemData(DRItem dRItem, DRAssetsPath dRAssetsPath, ItemGroupData itemGroupData)
        {
            this.dRItem = dRItem;
            this.dRAssetsPath = dRAssetsPath;
            this.itemGroupData = itemGroupData;
        }

    }
}