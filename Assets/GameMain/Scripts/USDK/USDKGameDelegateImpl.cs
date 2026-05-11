using GPC.Core.VO;
using GPC.Framework;

public class USDKGameDelegateImpl : GPCGameDelegate
{
    // 登录游戏服后由游戏侧赋值
    public string charId = "", charName = "", charLevel = "";
    // ⚠️ serverId + charId 总长度 ≤ 25（Google Play 支付限制）
    public int serverId = 0;
    public string lineId = "";

    public GPCGameCharacter GetGameCharacter()
    {
        var c = new GPCGameCharacter(charId);
        c.SetCharName(charName);
        c.SetLevel(charLevel);
        return c;
    }

    public GPCGameServer GetGameServer()
    {
        var s = new GPCGameServer(serverId);
        s.SetLineId(lineId);
        return s;
    }
}
