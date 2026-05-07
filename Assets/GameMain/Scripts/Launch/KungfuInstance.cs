using GPC.Core.Configuration;
using GPC.Framework;

namespace Flower
{
    public static class KungfuInstance
    {
        public static void PreInit(GPCConfigurationProvider configurationProvider)
        {
            Kungfu.ShareInstance.Init(configurationProvider);
        }

        public static Kungfu Get()
        {
            return Kungfu.ShareInstance;
        }
    }
}
