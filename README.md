# SoloStone 简体中文补丁

**汉化补丁 v0.7.1** · 适用于 [SoloStone 0.7.0 Windows 版](https://github.com/KeyStarr/SoloStone/releases/tag/v0.7.0)

[下载中文补丁](https://github.com/Hajiroxx/SoloStone-zh-CN/releases/download/v0.7.1/SoloStone-zh-CN-v0.7.1-easy.zip) · [浏览 121 套中文指南](GUIDES.md) · [查看发布记录](https://github.com/Hajiroxx/SoloStone-zh-CN/releases)

## 相比原版，哪些内容有了中文？

补丁翻译 SoloStone 自带的界面和说明。对局中的卡牌名称优先使用炉石客户端的本地化文本，建议将游戏语言设为简体中文。

| 区域 | 汉化范围 |
| --- | --- |
| 启动器 | 版本信息、常用按钮、启动状态、离线保护说明，以及切换 AppContainer 和 Windows 防火墙时的检查与确认提示 |
| 游戏界面 | 欢迎页、主菜单、设置、玩家档案、商店、奖励、事迹和成就提示 |
| 游戏模式 | 竞技场、单人冒险等模式的入口、介绍和相关操作提示 |
| 套牌与统计 | 套牌选择和编辑界面、社区常用套牌简称、套牌战绩和职业对阵统计 |
| 套牌指南 | 121 套牌的「套牌打法」和「起手留牌」，共 242 页 |
| 对局记牌器 | 己方与对手卡牌、手牌和牌库数量、起手留牌与胜率、攻击力、奥秘助手、手牌来源和卡牌历史 |

部分弹窗和错误信息仍为英文。客户端无法提供本地化卡名时，记牌器会显示原名或卡牌 ID。

## 安装或升级

1. 确认原版 SoloStone 为 **0.7.0**，退出游戏和启动器。
2. [下载 v0.7.1 安装包](https://github.com/Hajiroxx/SoloStone-zh-CN/releases/download/v0.7.1/SoloStone-zh-CN-v0.7.1-easy.zip)，完整解压后再运行脚本。
3. 双击 **`安装汉化.bat`** 安装游戏内汉化。脚本会备份插件和清单并同步校验值，不修改存档。
4. 如需中文启动器，再双击 **`汉化启动器.bat`**。完成后通过 SoloStone 启动游戏。

两项汉化可以单独安装。已安装上一版补丁的玩家可直接运行对应脚本升级。

<details>
<summary>手动安装（可选）</summary>

请先退出游戏和启动器。

1. 下载上方安装包，解压后保留完整目录。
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
787A02D0255418B2691DFA46F9DBD404A252331F9428EF59C5B0C2A9479D7890
```

</details>

## 常见问题

**怎么确认补丁生效？**

进入「其他模式」，查看是否显示「单人冒险」。回到主界面，将鼠标悬停在「事迹」上，应能看到中文说明或新成就提示。

**怎么打开记牌器？**

在「选项 → 记牌器设置」中勾选己方或对手记牌器。进入对局后，默认按 T 显示或隐藏面板。

**为什么启动器显示 0.7.0，日志却写着 0.6.0？**

本版使用的上游源码仍将 BepInEx 插件版本标为 0.6.0。请以启动器显示的 SoloStone 版本为准。

**旧套牌的名字会变吗？**

补丁会根据配方 ID 和旧默认名称显示社区简称。如果你自定义的名称恰好与旧默认名称相同，也可能显示为简称。

**如何还原？**

先退出游戏和启动器。如果已升级到其他版本，请勿用 0.7.0 的备份覆盖新版文件。

- **启动器**：双击 `还原启动器.bat`。
- **从官方原版一键安装**：双击解压目录中的 `还原原版.bat`。自动备份保存在 `%LOCALAPPDATA%\SoloStone\backups\zh-CN-0.7.0`。
- **此前手动安装**：使用当时自行备份的两份 DLL 和两份清单，分别放回原位。

## 反馈与开发

发现漏译、文字截断或卡名错误时，欢迎[提交 Issue](https://github.com/Hajiroxx/SoloStone-zh-CN/issues)，附上游戏版本、进入该界面的步骤和截图。

[源码与构建说明](zh_CN_translation/README.md) · [许可](LICENSE) · [附加许可](LICENSE-ADDITIONAL-PERMISSION.md) · [上游声明](NOTICE)

本项目为非官方玩家汉化，与暴雪娱乐无关。请使用自己合法取得的游戏客户端。
