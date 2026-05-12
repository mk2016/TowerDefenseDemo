using GPC.Modules.Account.Delegate;

namespace Flower
{
    public class GPCGoogleAccountProfileWindowsImpl : GPCGoogleProfileDelegateImpl
    {
        private readonly string appId;
        private readonly string secret;

        public GPCGoogleAccountProfileWindowsImpl(string appId, string secret)
        {
            this.appId = appId;
            this.secret = secret;
        }

        public override string ThirdPlatformAppId() => appId;
        public override string ThirdPlatformSecret() => secret;
    }
}
