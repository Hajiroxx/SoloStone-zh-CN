# 0.8.1 汉化开发说明

上游版本固定为 [0ffe314](https://github.com/KeyStarr/SoloStone/tree/0ffe314546a780b715fdbe7841fa9ce1da7858e3)。本次修改包括中文界面、指南换行、套牌名显示兼容和资源翻译。

- plugin 仅保存修改过的 C# 文件，构建时优先于上游同路径文件。
- data 提供新版 JSON。套牌名称、打法、留牌及卡牌 ID 在 shop/recipes-v1.json。更新名称时同步检查 catalog-v1.json、NPC 套牌及 LocalProfile.cs 的旧名映射。
- 旧版 translate*.py 及词典仅作参考，直接运行可能覆盖新版数据。
- 卡名校对使用 HearthstoneJSON 254477 的 zhCN 数据。指南的两页分别为 strategy 和 mulligan。

## 在 Windows 重新构建

使用 PowerShell 7（需包含 Roslyn）和 .NET Framework 4.8，准备未修改的 0.8.1 Windows 插件、已安装客户端及其原版引擎。在本仓库根目录运行，路径按实际位置调整。

```powershell
git clone https://github.com/KeyStarr/SoloStone ../SoloStone
git -C ../SoloStone checkout 0ffe314546a780b715fdbe7841fa9ce1da7858e3
./zh_CN_translation/build.ps1 -Client D:/SoloStone -Upstream ../SoloStone -Original D:/Backup/SoloStone.Plugin.dll
```

脚本从原版插件读取嵌入资源，替换中文数据及冒险、合作模式的显示名称，输出到 build 下的独立目录，不直接安装。编译环境或源文件顺序不同可能导致哈希不同。打包前请将实际 DLL 的 SHA-256 同步到 install.ps1 和根目录 README.md。
