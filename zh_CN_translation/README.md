# SoloStone 简体中文汉化补丁

基于 SoloStone `main` 分支（Alpha 0.5.0，炉石客户端 37.0.0.254477）制作的**源码级完整汉化**。

> 本目录（`zh_CN_translation/`）是汉化补丁的工作区，包含：已汉化的数据文件、汉化用脚本、原始文件备份，以及本说明。
> 汉化补丁的最终产物是一个**已编译的中文版 `SoloStone.Plugin.dll`**，替换到游戏目录即可生效。

---

## 一、这是什么

一套**完整的中文汉化**，覆盖 SoloStone 作者原创的、会显示给玩家的全部英文文本，并把暴雪的游戏内容名称
替换为《炉石传说》官方简体中文译名。

与常见的"纯资源包"不同，SoloStone 的很多界面文字**硬编码在 C# 源码里**（作者在 `GameLanguage.cs` 里明确写了
"Menus only SoloStone has stay in English"），并且数据文件在编译时被嵌入进插件 DLL（`GetManifestResourceStream` 读取），
**磁盘上没有独立文件**。因此这份汉化必须**改源码 + 重新编译**才能覆盖完整，本补丁就是这么做的。

**卡牌文本不需要翻译**：SoloStone 本身已内置炉石官方简体中文卡牌文本（`facts/violet-hold-2026-09.zhCN.json`），
游戏本体界面会跟随你的客户端语言自动显示中文。本汉化补齐的是**作者自己写的、原本只能显示英文的部分**。

---

## 二、汉化范围

### 1. 数据文件（JSON，编译进 DLL）

| 文件 | 翻译内容 | 数量 |
|------|----------|------|
| `data/npc/personalities-v1.json` | 对手性格类型名（label）+ 性格描述（blurb） | 10 组 |
| `data/npc/notables-v1.json` | 60 个固定 NPC 的人物简介（bio） | 60 条 |
| `data/shop/catalog-v1.json` | 商店商品描述（卡包规则、皮肤/卡背/硬币/棋盘/主题名、卡组玩法说明） | 367 条 |
| `data/npc/decks-v1.json` | 卡组名 | 59 条 |
| `data/shop/recipes-v1.json` | 配方名 + 卡组名（`archetype` 字段，屏幕显示用） | 72 + 72 条 |

### 2. 源码级 UI 汉化（`.cs` 文件，编译进 DLL）

| 模块 | 文件 | 覆盖内容 |
|------|------|----------|
| 难度选择 | `plugin/NpcDifficultyIds.cs` | 简单/中等/困难/极难 + 描述 |
| 节奏选择 | `plugin/GrindTiers.cs` | 休闲玩家/普通玩家/肝帝/正式服 |
| 存档管理 | `plugin/NativeProfileSelector.cs` | 创建/选择存档、存档名称、沙盒选项等 |
| 主界面 | `plugin/NativeHomeUI.cs` | 首页按钮与提示 |
| 商店 | `plugin/NativeShop.cs` | 商店标签、购买、商品说明 |
| 奖励 | `plugin/NativeRewardUI.cs` | 奖励弹窗文案 |
| 合成 | `plugin/NativeCrafting.cs` | 合成/分解界面 |
| 卡组编辑器 | `plugin/NativeDeckEditor.cs` | 卡组编辑、删除确认 |
| 配方指南 | `plugin/NativeRecipeGuide.cs` | 套牌配方说明 |
| 运行模式 | `plugin/NativeRunModes.cs` | 模式选择 |
| 语言设置 | `plugin/GameLanguage.cs` | 语言相关文案 |
| 新手引导 | `plugin/NativeStarterText.cs` | 新手提示文本 |
| 掌机界面 | `plugin/HandheldUi.cs` | Deck 掌机模式 |
| 设置 | `plugin/PlainCardsSettings.cs` | 设置选项 |
| 借用套牌 | `plugin/LocalDecks.cs` | 11 套新手起始套牌的名称 + 玩法描述 |
| 欢迎弹窗 | `plugin/NativeWelcomeText.cs` | 欢迎界面标题、正文、礼物滚动 |
| 帮助弹窗 | `plugin/NativeHelpText.cs` | 关于/帮助界面 |
| 游戏菜单 | `plugin/NativeGameMenuTidy.cs` | 「切换存档」按钮 |
| 报告问题 | `plugin/NativeReportUI.cs` | 「报告问题」按钮 |

### 3. 成就系统汉化

| 文件 | 覆盖内容 |
|------|----------|
| `plugin/LocalAchievements.cs` | 64 个成就的名称 + 条件描述 + 5 个地下城 Boss 名 + 动态成就文本 |
| `plugin/LocalAchievementFeats.cs` | 分类名/子分类名、Summary 简述、等级奖励、卡牌精通、金色英雄头像等动态文本 |

### 4. 借用套牌命名（官方风格）

11 套新手借用套牌按**炉石官方套牌的命名风格**（抓核心机制/主题、2~4 字精炼短语）翻译：

法术烈焰（法师）、白银之手（圣骑士）、神圣新星（牧师）、巨龙守卫（战士）、林地生长（德鲁伊）、
陷阱阵线（猎人）、夺命连击（潜行者）、唤雷元素（萨满）、邪能契约（术士）、邪能狩猎（恶魔猎手）、
亡灵大军（死亡骑士）。

---

## 三、成品用法（推荐）

如果你只是**想玩到中文版**，不需要编译，直接替换已经编译好的 DLL 即可：

1. **关闭游戏**（确保 SoloStone 和炉石都没在运行）。
2. 找到游戏实际运行目录（`%LOCALAPPDATA%\SoloStone\install.json` 里的 `clientPath` 字段），备份原文件：
   ```
   <clientPath>\BepInEx\plugins\SoloStone.Plugin.dll
   ```
3. 用本补丁的中文版 `SoloStone.Plugin.dll` 替换它。
4. **同步哈希**（重要，否则启动器会报 `File check failed`）：启动器会校验 DLL 的 SHA-256，
   需要把新 DLL 的哈希写入以下两个文件里的 `pluginSha256` 字段，以及 `files` 里
   `BepInEx/plugins/SoloStone.Plugin.dll` 的对应条目：
   - `%LOCALAPPDATA%\SoloStone\install.json` → `payload.pluginSha256`
   - `%LOCALAPPDATA%\SoloStone\app\payload.json` → `pluginSha256`

   **一键同步（推荐，Windows 免依赖）**：双击运行本目录的批处理文件即可，无需安装 Python：
   ```bat
   sync_hash.bat
   ```
   或者直接运行 PowerShell 脚本：
   ```powershell
   .\sync_hash.ps1              # 自动从 install.json 的 clientPath 定位 DLL 并同步
   .\sync_hash.ps1 -DllPath "D:\路径\SoloStone.Plugin.dll"   # 手动指定 DLL 路径
   .\sync_hash.ps1 -DryRun      # 只计算显示，不写入
   ```
   如果装了 Python，也可运行等价脚本：
   ```bash
   python sync_hash.py
   ```
   脚本会自动定位 DLL、计算 SHA-256 并写入上述 4 处字段（用字符串精确替换，不改动原文件格式）。

5. 启动 SoloStone，验证界面为中文。

> ⚠️ **卡组名汉化需要开新存档才生效**：商店里的 72 个配方卡组名（`archetype` 字段）和 11 套借用
> 套牌名在**新建存档时**才写入存档数据。如果你用已有存档，替换 DLL 后卡组名仍是英文（旧存档里存的是
> 编译前抓取时的英文名）。要看到中文卡组名，请**新建一个存档**。

> 计算哈希（PowerShell）：
> ```powershell
> Get-FileHash "<clientPath>\BepInEx\plugins\SoloStone.Plugin.dll" -Algorithm SHA256
> ```

---

## 四、从源码重新构建

如果你改了翻译内容，或想自己编译出中文版 DLL：

### 环境准备

- **.NET SDK 10.0.402**（项目 `global.json` 锁定，`rollForward: disable`；免安装版解压到 `dotnet-sdk/` 目录）
- 你自己的炉石客户端作为 reference 库（复制客户端 DLL 到 `references/game/`，BepInEx DLL 到 `references/bepinex/`）

### 编译命令

```bash
dotnet build plugin/OfflineProbe.csproj -c Debug -p:EngineSource=true -p:Installer=true -p:NuGetAudit=false
```

编译产物位于 `plugin/bin/Debug/net48/SoloStone.Plugin.dll`，0 错误即为成功（现有约 75 个
`CS0649`/`CS0169` 字段警告为项目固有，与汉化无关）。

### 部署

编译完成后，按「三、成品用法」的步骤替换 DLL 并同步哈希。

---

## 五、翻译原则与注意事项

1. **只翻 SoloStone 自创的硬编码字符串**；炉石客户端原生字符串（`NativeStrings.Get("GLOBAL_...")`）
   跟随客户端语言，不翻。
2. **日志、调试、异常消息不翻**（便于排查问题）。
3. **暴雪角色名、扩展包名、卡背名** 均采用炉石官方简体中文译名。
4. **NPC 的 BattleTag 式昵称**（如 "Dragonyyyy"、"TempoTeddy"）保留英文，因为它们是 ID 性质的对战昵称。
5. **翻译源码只能改字符串字面量**，绝不能用通用词做全局替换——曾因把 "Classes"/"Progression"/
   "Collection"/"Career" 等通用词全局替换成中文，误伤 `System.Collections.Generic`、
   `SupportedClasses`、`LocalCoreProgression` 等代码标识符导致编译失败。务必精确匹配。

---

## 六、文件清单

```
zh_CN_translation/
├── README.md                     本说明
├── data/                         已汉化的数据文件（替换仓库 SoloStone/data/ 下对应文件）
│   ├── npc/
│   │   ├── personalities-v1.json
│   │   ├── notables-v1.json
│   │   └── decks-v1.json
│   └── shop/
│       ├── catalog-v1.json
│       └── recipes-v1.json
├── dict_zh.py                    暴雪内容官方中文译名词典
├── deck_desc_zh.py               卡组/配方玩法描述翻译
├── translate.py                  数据文件汉化脚本
├── translate_archetype.py        卡组名（archetype 字段）汉化脚本
├── translate_achievements.py     成就系统汉化脚本
├── sync_hash.bat                 哈希一键同步（Windows 双击运行，免依赖）
├── sync_hash.ps1                 哈希同步 PowerShell 脚本
├── sync_hash.py                  哈希同步 Python 脚本（等价实现）
└── backup_original/              原始文件备份（原始 DLL、原始 install.json、原始 JSON）
```

源码级汉化直接改在 `plugin/*.cs` 文件里（见「二、汉化范围」表格），未单独另存副本。

---

## 七、版本与已知边界

- **基于版本**：SoloStone Alpha 0.5.0 / 炉石客户端 37.0.0.254477。
- **卡组名**：SoloStone 的 72 个配方卡组与 11 套借用套牌均为作者自创原型，大多数在社区（NGA、
  旅法师营地）没有现成的通俗叫法，采用直译或官方风格命名，与真实对战的常见卡组名未必一一对应。
- **借用套牌**：11 套新手借用套牌是作者用核心卡自组的新手套牌，**卡组内容**与炉石官方 2024 年国服
  回归借用套牌（元素之力、污手的美德等）并非同一批牌，套牌名仅按官方命名风格翻译。
- 汉化仅改显示文本，不改变任何游戏逻辑、卡牌规则或存档格式。
