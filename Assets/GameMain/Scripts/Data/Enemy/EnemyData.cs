
namespace Flower.Data
{
    public class EnemyData
    {
        private DREnemy dREnemy;
        private ProjectileData projectileData;

        public int Id => dREnemy.Id;

        public string NameId => GameEntry.Localization.GetString(dREnemy.NameId);

        public int EntityId => dREnemy.EntityId;

        public string Type => dREnemy.Type;

        public float MaxHP => dREnemy.MaxHP;

        public int Damage => dREnemy.Damage;

        public int ProjectileEntityId => dREnemy.ProjectileEntityId;

        public string ProjectileType => dREnemy.ProjectileType;

        public ProjectileData ProjectileData => projectileData;

        public int ProjectileDataId => dREnemy.ProjectileData;

        public float FireRate => dREnemy.FireRate;

        public float Range => dREnemy.Range;

        public bool IsMultiAttack => dREnemy.IsMultiAttack;

        public float AddEnergy => dREnemy.AddEnergy;

        public float Speed => dREnemy.Speed;

        public EnemyData(DREnemy dREnemy, ProjectileData projectileData)
        {
            this.dREnemy = dREnemy;
            this.projectileData = projectileData;
        }

    }
}


