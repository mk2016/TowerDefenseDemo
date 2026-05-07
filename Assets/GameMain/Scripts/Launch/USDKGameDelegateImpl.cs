using GPC.Core.VO;
using GPC.Framework;

namespace Flower
{
    /// <summary>
    /// GPCGameDelegate 实现：为 SDK 提供游戏角色和服务器信息。
    /// 在玩家登录游戏服、取得角色信息后，需更新 charId / charName / charLevel / serverId / lineId。
    /// </summary>
    public class USDKGameDelegateImpl : GPCGameDelegate
    {
        // 游戏角色信息，登录游戏服后由游戏侧赋值
        public string charId = "";
        public string charName = "";
        public string charLevel = "";

        // 游戏服务器信息，登录游戏服后由游戏侧赋值
        // ⚠️ serverId + charId 总长度不能超过 25 个字符（Google Play 支付限制）
        public int serverId = 0;
        public string lineId = "";

        public GPCGameCharacter GetGameCharacter()
        {
            var character = new GPCGameCharacter(charId);
            character.SetCharName(charName);
            character.SetLevel(charLevel);
            return character;
        }

        public GPCGameServer GetGameServer()
        {
            var server = new GPCGameServer(serverId);
            server.SetLineId(lineId);
            return server;
        }
    }
}
