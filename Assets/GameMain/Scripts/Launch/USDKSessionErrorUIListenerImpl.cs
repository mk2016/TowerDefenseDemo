using System;
using GPC.Core.Error;
using GPC.Core.UI;
using GPC.Foundation.Wrappers.Helpers;
using GPC.Framework.Listener;
using GPC.Modules.Account;
using GPC.Modules.Account.Delegate;
using UnityEngine;

namespace Flower
{
    /// <summary>
    /// 会话错误监听：登录过期、账号被封禁时触发。
    /// 使用 UI 组件接入方式（GPCGlobalSessionErrorUIListener）。
    /// </summary>
    public class USDKSessionErrorUIListenerImpl : GPCGlobalSessionErrorUIListener
    {
        /// <summary>
        /// 会话失效（登录过期）。
        /// showNotice 是 SDK 内置的重新登录提示 UI，直接调用即可。
        /// </summary>
        public void OnSessionInvalidated(GPCError error, GPCSession previousSession, GPCUIGeneralAction showNotice)
        {
            showNotice?.Invoke();
        }

        /// <summary>
        /// 账号被封禁。
        /// showNotice 是 SDK 内置的封禁提示 UI，调用后玩家确认会退出游戏。
        /// </summary>
        public void OnBanned(GPCSession previousSession, GPCUIGeneralAction showNotice, ScenarioOnBanned scenario, string bannedUserId)
        {
            if (scenario == ScenarioOnBanned.General)
            {
                showNotice?.Invoke(() =>
                {
                    Debug.Log("[USDK] OnBanned: exit game");
                    ApplicationHelper.Quit();
                });
            }
        }
    }
}
