# STS2mod · 化血与混沌形态

《杀戮尖塔2》独立扩展 Mod（`v0.1.0`）。目标：游戏 `public-beta v0.114.0`，BaseLib `3.4.9`。

**独立于「混沌 ChaosMod」**：不会覆盖 FOOL 身份、初始遗物或混沌的五职业卡池。原先单独安装过的 `HuaxueMod` 建议先禁用，以免两份「化血」重复。

## 内容

| 内容 | 设定 |
| --- | --- |
| 化血 | 铁甲战士稀有能力牌；2费；失去生命值时，每次HP损失事件抽1张。升级后1费。 |
| 混沌形态＋ | 3费、先古稀有度技能、固有。将随机1张**其他职业已升级的形态牌**加入手牌，该牌仅本回合免费打出。 |
| 欧洛巴斯「混沌启示」 | 新增先古遗物奖励选项：获得时把**混沌形态＋**加入牌组。原有奖励保留。 |

### 化血判定

真正减少当前 HP 才触发；被格挡抵消的攻击不触发。单次损失5点仍抽1张；多段实际损失分别触发。两张化血打出后，Buff叠为2层，每次真实失血抽2张。自身卡牌造成的HP损失也生效。

### 随机形态池

明确包含：铁甲战士的**恶魔形态**；静默猎手的**蛇形态、幽灵形态**；故障机器人的**回响形态**；亡灵契约师的**死神形态**；储君的**神话形态**；愚者的**虚空形态**。自动排除当前职业的形态牌，按**候选卡牌**等概率抽选。

特别说明：幽灵形态在游戏中属于先古稀有度，普通 `CardFactory.GetDistinctForCombat` 会排除先古牌；本Mod使用战斗随机数从指定候选池选取，再以正常战斗卡牌创建流程加入手牌。

### 欧洛巴斯的新增遗物

「混沌启示」作为额外奖励加入欧洛巴斯第三奖励池；仍按照原版的三池抽取机制随机出现，**并非每次访问都保证出现**。获得时加入的是升级过的 `混沌形态+`，该卡平时不通过自然卡牌奖励获得。

卡图暂时使用游戏自带占位图，遗物与力量图标暂用游戏内置图标，避免在没有新美术的情况下引入缺失资源。

## Windows 安装（源码构建）

本仓库保存 **C# 源码、本地化和编译脚本**，不含游戏 DLL、不含预编译安装包。需要安装 `.NET 9 SDK`、游戏，以及 BaseLib 3.4.9。构建与安装模式参考此前成功加载的 HuaxueMod v0.1.2。

1. 关闭游戏。点击本仓库 **Code → Download ZIP**，解压后进入包含 `STS2mod.csproj` 的目录。
2. 确认游戏所在目录，例如 `D:\SteamLibrary\steamapps\common\Slay the Spire 2`，其中应有 `data_sts2_windows_x86_64\sts2.dll`。
3. 在解压后的项目根目录启动 PowerShell，运行：

```powershell
powershell -ExecutionPolicy Bypass -File .\build-and-install.ps1 -GameDir "D:\SteamLibrary\steamapps\common\Slay the Spire 2"
```

脚本自动用 .NET SDK 编译，并通过 PckPacker 打包 `STS2mod.pck`。它会在确认 DLL/PCK/JSON 都存在后，备份旧 `mods\STS2mod` 到游戏目录下 `STS2mod-backups`，然后安装到：

```text
<游戏目录>\mods\STS2mod\STS2mod.dll
<游戏目录>\mods\STS2mod\STS2mod.pck
<游戏目录>\mods\STS2mod\STS2mod.json
```

**不自动删除旧 HuaxueMod**，如果仍安装，将显示重复卡牌风险提示。源码和资源更新需要重新构建，不要将 ZIP 本身直接拖入 `mods`。

## 验证与状态

- `python3 scripts/check_source.py`：离线检查源码里的配置、机制和本地化。GitHub Actions 同样会运行该检查。
- 实机验收步骤见 [docs/TESTPLAN_zh-CN.md](docs/TESTPLAN_zh-CN.md)。
- **尚未通过 Windows C# 编译、PCK 安装和实际游戏对局测试。** 离线静态检查不等于编译/实机成功；请以安装脚本输出及游戏日志为准。

本仓库的 Mod 与既有 ChaosMod 的欧洛巴斯强化遗物补丁没有直接依赖关系。
