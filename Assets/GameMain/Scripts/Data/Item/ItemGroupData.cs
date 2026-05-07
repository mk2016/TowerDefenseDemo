namespace Flower.Data
{

    public sealed class ItemGroupData
    {
        private DRItemGroup dRItemGroup;
        private PoolParamData poolParamData;

        public int Id => dRItemGroup.Id;

        public string Name => dRItemGroup.Name;

        public PoolParamData PoolParamData => poolParamData;

        public ItemGroupData(DRItemGroup dRItemGroup, PoolParamData poolParamData)
        {
            this.dRItemGroup = dRItemGroup;
            this.poolParamData = poolParamData;
        }
    }
}
