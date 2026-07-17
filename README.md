# OC2RandomColor

胡闹厨房 2 / Overcooked! 2 的 BepInEx Mod。

当前版本：`1.05`

## 功能

- `随机位置`：每局开始时随机打乱最多 4 名玩家的出生/控制位置。
- `随机颜色`：每局开始时随机打乱玩家之间的颜色分配。
- `随机厨师`：每局开始时为玩家随机分配原版厨师。
- `隐藏玩家脚下光圈`：隐藏玩家脚下的 Idle 指示光圈，适合直播时不想暴露自己位置。

随机位置、随机颜色、随机厨师主要在主机端生效。回合结束进入结算流程时，Mod 会尝试恢复临时修改过的厨师、颜色和玩家实体状态。

## 配置

通过 BepInEx Configuration Manager 或以下配置文件修改：

`BepInEx/config/dev.momo.overcooked.randomcolor.cfg`

- `功能开关 -> 随机位置`
- `功能开关 -> 随机颜色`
- `功能开关 -> 随机厨师`
- `功能开关 -> 隐藏玩家脚下光圈`

## 安装

1. 安装 BepInEx 到 Overcooked! 2 游戏目录。
2. 从 [Releases](https://github.com/chanmooo/OC2RandomColor/releases) 下载 `OC2RandomColor.dll`。
3. 将 `OC2RandomColor.dll` 放入：

   `Overcooked! 2/BepInEx/plugins/`

4. 启动游戏。
5. 首次启动后可在 BepInEx 配置文件或 Configuration Manager 中调整功能开关。

## 构建

项目目标框架为 `.NET Framework 3.5`，引用依赖位于 `lib/` 目录。

```powershell
MSBuild.exe OC2RandomColor.csproj /p:Configuration=Release
```
