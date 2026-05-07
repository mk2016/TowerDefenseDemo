
namespace Flower.Data
{
    public sealed class EntityGroupData
    {
        private DREntityGroup dREntityGroup;
        private PoolParamData poolParamData;

        public int Id => dREntityGroup.Id;

        public string Name => dREntityGroup.Name;

        public PoolParamData PoolParamData => poolParamData;

        public EntityGroupData(DREntityGroup dREntityGroup, PoolParamData poolParamData)
        {
            this.dREntityGroup = dREntityGroup;
            this.poolParamData = poolParamData;
        }
    }
}
