
namespace Flower.Data
{
    public sealed class EntityData
    {
        private DREntity dREntity;
        private DRAssetsPath dRAssetsPath;
        private EntityGroupData entityGroupData;

        public int Id => dREntity.Id;

        public string Name => dREntity.Name;

        public string AssetPath => dRAssetsPath.AssetPath;

        public EntityGroupData EntityGroupData => entityGroupData;

        public EntityData(DREntity dREntity, DRAssetsPath dRAssetsPath, EntityGroupData entityGroupData)
        {
            this.dREntity = dREntity;
            this.dRAssetsPath = dRAssetsPath;
            this.entityGroupData = entityGroupData;
        }

    }
}

