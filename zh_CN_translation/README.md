# 汉化补丁 v0.8.2 开发说明

上游 SoloStone 0.8.1 版本固定为 [0ffe314](https://github.com/KeyStarr/SoloStone/tree/0ffe314546a780b715fdbe7841fa9ce1da7858e3)。本次修改包括中文界面、指南换行、套牌名显示兼容和资源翻译。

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

## 复核和打包

在仓库根目录使用 PowerShell 7 和 Node.js。将选定的构建产物复制至根目录，更新上面提到的两处校验值。原版测试目录需包含官方 0.8.1 的 SoloStone.Plugin.dll、SoloStone.exe 与 Mono.Cecil.dll。关闭游戏及启动器后再跑安装测试。

```powershell
node ./zh_CN_translation/tools/audit.cjs ../SoloStone
./zh_CN_translation/tools/test.ps1 -Dll ./SoloStone.Plugin.dll -Client D:/SoloStone
./zh_CN_translation/tools/test-install.ps1 -Official D:/Backup -Folder ./zh_CN_translation/build/test
./zh_CN_translation/tools/package.ps1 -Client D:/SoloStone -Upstream ../SoloStone -Output ../SoloStone-zh-CN-v0.8.2.zip
```

- ZhCardNames.cs 读取 data/card-names.tsv。build.ps1 将其嵌入插件，并从 data/tombs-zh.json 匹配首领与战利品名称。
- audit.cjs 对照上游校验商店和 NPC 数据、占位符、术语及卡牌引用。build/audit/review.json 中的 candidates 需要人工确认是否为界面文案。
- 为 audit.cjs 追加另一个上游源码目录作为第二个参数可生成 migration.json 和数据草稿。只有原文字段未变且 ID 匹配时才复用译文。新增或修改的源码文案需人工合并。
- test.ps1 调用编译后的段位、奖励和指南代码。test-install.ps1 在新建的模拟目录内运行安装和还原，保留测试副本供排查。
- package.ps1 重新检查中文数据、插件和文档中的哈希，生成带 SHA256SUMS.txt 的新压缩包。包中不包含官方启动器、客户端、构建缓存或旧版翻译脚本。启动器汉化由本机官方文件生成。
