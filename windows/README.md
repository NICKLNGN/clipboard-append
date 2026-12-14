# Clipboard Append for Windows

从仓库的 Releases 下载对应架构的 ZIP（x64 适用于 Intel 和 AMD 电脑，ARM64 适用于 Windows on Arm）。解压后查看随包提供的 [.NET 许可证和第三方声明](licenses/README.md)，再双击 EXE。程序在任务栏通知区域运行，可从托盘图标退出。

1. 在任意普通桌面应用中选中文字，或在文件资源管理器中选中文件和文件夹，按 `Ctrl+C` 复制第一批。
2. 选中下一段文字或下一批文件，按 `Ctrl+Alt+C`，然后松开按键。可以继续追加多段或多批。
3. 在目标位置按 `Ctrl+V` 一次粘贴。从头开始时用普通的 `Ctrl+C`。

文字直接相连，拼接处去掉空格和换行，段内空白保留。文件和文件夹会作为一批粘贴，重复选中的同一路径只保留一份。每次合并使用同一种内容类型。

适用于支持标准 `Ctrl+C` 的 Windows 桌面应用。以管理员身份运行的应用受 Windows 输入权限限制。

## 构建

需要 .NET 10 SDK。将 `win-x64` 换成 `win-arm64` 可构建 ARM64 版本。

```sh
dotnet publish windows/ClipboardAppend.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:EnableCompressionInSingleFile=true -p:DebugType=none
```
