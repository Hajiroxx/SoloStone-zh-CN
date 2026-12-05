# SoloStone 简体中文汉化补丁

给 [SoloStone](https://github.com/KeyStarr/SoloStone)（《炉石传说》离线单机 Mod）做的**源码级完整简体中文汉化**。

SoloStone 的界面文字大量硬编码在 C# 源码里，数据文件也在编译时嵌入进插件 DLL，磁盘上没有独立文件，所以这份汉化不是简单的资源包，而是**改源码 + 重新编译**后的完整产物。

## 快速开始

1. **关闭游戏**（SoloStone 和炉石都要退出）。
2. 找到游戏实际运行目录（`%LOCALAPPDATA%\SoloStone\install.json` 里的 `clientPath` 字段）。
3. 用本仓库根目录的 `SoloStone.Plugin.dll` 替换：
   ```
   <clientPath>\BepInEx\plugins\SoloStone.Plugin.dll
   ```
4. **同步哈希**（重要，否则启动器报 `File check failed`）：把新 DLL 的 SHA-256 写入 `install.json` 和 `app/payload.json` 里的 `pluginSha256` 字段及 `files` 对应条目。

   **一键同步（推荐，Windows 免依赖）**：双击运行补丁自带的批处理文件即可，无需安装 Python：
   ```
   zh_CN_translation\sync_hash.bat
   ```
   脚本会从 `install.json` 的 `clientPath` 自动定位 DLL、计算哈希并写入 4 处，无需手动操作。

   如果装了 Python，也可以运行等价脚本：
   ```bash
   python zh_CN_translation/sync_hash.py
   ```

   也可以手动计算哈希（PowerShell）：
   ```powershell
   Get-FileHash "<clientPath>\BepInEx\plugins\SoloStone.Plugin.dll" -Algorithm SHA256
   ```
   然后写入 `install.json` 的 `payload.pluginSha256` 和 `app/payload.json` 的 `pluginSha256`。
5. 启动 SoloStone，验证界面为中文。

> ⚠️ **卡组名汉化需要开新存档才生效**：商店里的 72 个配方卡组名和 11 套借用套牌名在**新建存档时**才写入存档数据。用已有存档的话，替换 DLL 后卡组名仍是英文。要看到中文卡组名，请新建一个存档。

## 汉化范围

- **数据文件**：NPC 性格、人物简介、商店商品描述、卡组/配方名（72 个配方卡组名已按 NGA / 旅法师营地社区叫法对齐，如「蛋DK」「灌注德」「爆牌骑」「猪术」「口德」等）
- **源码级 UI**：存档管理、商店、合成、成就系统（64 个成就）、欢迎/帮助弹窗、游戏菜单、借用套牌等
- **卡牌文本**：SoloStone 本身已内置炉石官方简体中文卡牌文本，无需翻译

完整说明见 [`zh_CN_translation/README.md`](zh_CN_translation/README.md)。

## 目录结构

```
SoloStone-zh-CN/
├── README.md                     本说明
├── SoloStone.Plugin.dll          已编译的中文版成品（直接替换用）
└── zh_CN_translation/            补丁源码
    ├── README.md                 汉化补丁详细说明
    ├── data/                     已汉化的数据文件
    ├── translate*.py             汉化脚本
    ├── sync_hash.bat             哈希一键同步（Windows 双击运行，免依赖）
    ├── sync_hash.ps1             哈希同步 PowerShell 脚本
    ├── sync_hash.py              哈希同步 Python 脚本（等价实现）
    └── dict_zh.py                暴雪内容官方中文译名词典
```

## 从源码重新编译

详见 [`zh_CN_translation/README.md`](zh_CN_translation/README.md) 的「从源码重新构建」一节（需要 .NET SDK 10.0.402）。

## 免责声明

- 本汉化基于 SoloStone Alpha 0.5.0 / 炉石客户端 37.0.0.254477，仅修改显示文本，不改变任何游戏逻辑、卡牌规则或存档格式。
- SoloStone 是免费粉丝项目，与暴雪无关；本汉化补丁同样是非官方、非盈利的个人工作。
- 卡组名中，72 个配方卡组与 11 套借用套牌均为 SoloStone 作者自创原型，与真实对战的常见卡组名未必一一对应，卡组内容也非炉石官方借用套牌。
