# SoloStone 简体中文汉化补丁

适用于 [SoloStone 0.7.0](https://github.com/KeyStarr/SoloStone/releases/tag/v0.7.0) Windows 版。当前为测试版，包含套牌统计、商店、竞技场、成就、社区套牌简称和 [121 套双页指南](GUIDES.md)。已检查 242 页换行与卡牌引用，尚待游戏内完整测试。

## 安装

1. 退出游戏和启动器。打开 `%LOCALAPPDATA%\SoloStone\install.json`，查看 `clientPath`。
2. 将游戏目录和 `%LOCALAPPDATA%\SoloStone\app\payload` 下的 `BepInEx\plugins\SoloStone.Plugin.dll` 备份到插件目录外，同时备份 install.json 和 app\payload.json。
3. 用本仓库根目录的 [SoloStone.Plugin.dll](SoloStone.Plugin.dll) 替换上述两份插件。
4. 双击 `zh_CN_translation\sync_hash.bat` 同步校验值，再启动游戏。还原时一并恢复两份 DLL 和两份清单。

成品 SHA-256 为 `A74935D510BDC42BD5104C92C6D7EA10CDD13983260081F534B6A8A8A21FE5C3`。

游戏内卡名和机制采用简中术语，套牌名使用社区简称。旧存档按配方 ID 和旧默认名匹配显示简称。自行命名的套牌若与旧默认名完全相同，也会匹配。

[源码与构建说明](zh_CN_translation/README.md) · [许可](LICENSE) · [附加许可](LICENSE-ADDITIONAL-PERMISSION.md) · [上游声明](NOTICE)

本项目为非官方玩家汉化，与暴雪娱乐无关。请使用自己合法取得的游戏客户端。
