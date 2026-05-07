# TowerDefenseDemo — Claude Code 项目配置

## USDK 接入指南

@/Users/igg.mk/Documents/IGGSDK/claude-usdk/USDK.md

## 本项目 USDK 接入情况

- USDK 版本：0.21.0-su.20
- Game ID：YOUR_GAME_ID（需替换为阿波罗后台实际值）
- UI 主题：SlateGrey（B/C 级游戏）
- 屏幕方向：横屏（`false`）
- 初始化入口：`Assets/GameMain/Scripts/Launch/LunchGameBootstrap.cs`
- 已接入模块：初始化流程（PreInit / Agreement / AppConf / QuickLogin / Startup）

## 项目结构说明

- 启动场景：`Assets/GameMain/Scenes/LunchGame/LunchGame.unity`（Build Index 0）
- 主游戏场景：`Assets/GameMain/Scenes/GameStart/GameStart.unity`（Build Index 1）
- SDK 委托实现：`Assets/GameMain/Scripts/Launch/`
  - `USDKGameDelegateImpl.cs` — 角色/服务器信息（登录游戏服后赋值）
  - `USDKSessionErrorListenerImpl.cs` — 会话过期/封号处理
  - `USDKAgreementSigningCallbackImpl.cs` — 协议签署回调
  - `USDKQuickLoginListenerImpl.cs` — 快速登录回调
