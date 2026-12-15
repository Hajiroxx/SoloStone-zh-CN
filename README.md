# SoloStone 简体中文补丁

适用于 [SoloStone 0.7.0 Windows 版](https://github.com/KeyStarr/SoloStone/releases/tag/v0.7.0) · 测试版

用熟悉的套牌简称查找卡组，在游戏内查看中文打法、起手留牌和套牌统计。补丁也涵盖商店、竞技场、单人冒险和事迹等界面，卡名和机制沿用简体中文客户端的术语。

**想先看看套牌怎么打？** [浏览全部 121 套指南](GUIDES.md)。每套分为「套牌打法」和「起手留牌」两页，共 242 页。

## 0.7.0 汉化更新

- **优化套牌名称**：重新整理套牌译名，采用玩家常用的社区简称，方便在列表中快速辨认套牌。
- **汉化套牌指南**：完成 [121 套指南](GUIDES.md) 的中文翻译，涵盖「套牌打法」和「起手留牌」，共 242 页。
- **汉化套牌统计**，方便用中文查看各套牌的对战表现。
- 补齐「其他模式」中「单人冒险」的标题和介绍。
- 补齐主界面「事迹」按钮的悬停说明，以及有新成就时的奖励提示。

上一版汉化已在 0.7.0 上进入游戏主界面。本次修订已通过编译和资源检查，两处提示的实际显示效果仍待游戏内确认。

## 安装

1. 确认 SoloStone 已更新到 **0.7.0**，退出游戏和启动器。
2. [下载一键安装包（Windows）](https://github.com/Hajiroxx/SoloStone-zh-CN/releases/download/v0.7.0/SoloStone-zh-CN-v0.7.0-easy.zip)，完整解压到任意文件夹。
3. 双击 **`安装汉化.bat`**。看到「汉化安装成功」后，从 SoloStone 启动器进入游戏。

脚本自动查找游戏目录、备份插件和清单、替换两份插件并同步校验值，不修改存档。已安装本版汉化的玩家无需重复安装。

<details>
<summary>手动安装（可选）</summary>

请先退出游戏和启动器。

1. 下载 [SoloStone-zh-CN-v0.7.0.zip](https://github.com/Hajiroxx/SoloStone-zh-CN/releases/download/v0.7.0/SoloStone-zh-CN-v0.7.0.zip)，解压后保留完整目录。
2. 在资源管理器地址栏输入 `%LOCALAPPDATA%\SoloStone`，打开 `install.json`，找到 `clientPath`。这个值就是下表中的「游戏目录」。
3. 将下表四个文件备份到插件目录以外的位置。**两份 DLL 同名，请分开存放**，以免互相覆盖。
4. 用解压目录根部的 [SoloStone.Plugin.dll](SoloStone.Plugin.dll) 替换表中前两份文件。
5. 双击解压目录中的 [zh_CN_translation\sync_hash.bat](zh_CN_translation/sync_hash.bat)。脚本会更新两份清单中的插件校验值。确认没有报错后，从 SoloStone 启动器进入游戏。

| 文件 | 位置 |
| --- | --- |
| 游戏插件 | `<游戏目录>\BepInEx\plugins\SoloStone.Plugin.dll` |
| 启动器插件 | `%LOCALAPPDATA%\SoloStone\app\payload\BepInEx\plugins\SoloStone.Plugin.dll` |
| 安装清单 | `%LOCALAPPDATA%\SoloStone\install.json` |
| 启动器清单 | `%LOCALAPPDATA%\SoloStone\app\payload.json` |

</details>

<details>
<summary>查看本版 SoloStone.Plugin.dll 的 SHA-256</summary>

```text
252E9E1BAFB0B89EDF168A3AB52133D9FC26EF7B3F5E84669DC4B91A68A8CF9A
```

</details>

## 常见问题

**怎么确认补丁生效？**

进入「其他模式」，查看是否显示「单人冒险」。回到主界面，将鼠标悬停在「事迹」上，应能看到中文说明或新成就提示。

**为什么启动器显示 0.7.0，日志却写着 0.6.0？**

本版使用的上游源码仍将 BepInEx 插件版本标为 0.6.0。请以启动器显示的 SoloStone 版本为准。

**旧套牌的名字会变吗？**

补丁会根据配方 ID 和旧默认名称显示社区简称。如果你自定义的名称恰好与旧默认名称相同，也可能显示为简称。

**如何还原？**

先退出游戏和启动器。如果已升级到其他版本，请勿用 0.7.0 的备份覆盖新版文件。

- **从官方原版一键安装**：双击解压目录中的 `还原原版.bat`。自动备份保存在 `%LOCALAPPDATA%\SoloStone\backups\zh-CN-0.7.0`。
- **此前手动安装**：使用当时自行备份的两份 DLL 和两份清单，分别放回原位。

## 反馈与开发

发现漏译、文字截断或卡名错误时，欢迎[提交 Issue](https://github.com/Hajiroxx/SoloStone-zh-CN/issues)，附上游戏版本、进入该界面的步骤和截图。

[源码与构建说明](zh_CN_translation/README.md) · [许可](LICENSE) · [附加许可](LICENSE-ADDITIONAL-PERMISSION.md) · [上游声明](NOTICE)

本项目为非官方玩家汉化，与暴雪娱乐无关。请使用自己合法取得的游戏客户端。
