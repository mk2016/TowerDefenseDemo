using GPC.Framework;
using GPC.Core.Configuration;
namespace IGG.Game.Managers.NativePlatform
{
    public static class KungfuInstance
    {
        private static Kungfu instance;

        private static GPCConfigurationProvider provider;

        public static void SetConfigurationProvider(GPCConfigurationProvider configurationProvider)
        {
            provider = configurationProvider;
        }

        /// <summary>
        /// 复位
        /// </summary>
        public static void Reset(string newGameId)
        {
            if (instance != null)
            {
                instance.SwitchGameId(newGameId);
                instance.Uninitialize();
                instance = null;
            }
        }

        public static Kungfu Get()
        {
            if (instance == null)
            {
                instance = new Kungfu(provider);
            }
            return instance;
        }
    }
}