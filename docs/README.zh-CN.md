# Clipboard Append · 追加复制

[English](../README.md) · **简体中文** · [日本語](README.ja.md) · [Español](README.es.md)

先复制第一段或第一批文件，再从其他窗口继续追加，最后一次粘贴。macOS 版是 **Raycast 扩展**，Windows 版是**独立托盘应用**。

## 可以用来做什么

- **拼接散落在不同文档里的文字。** 从 PDF 复制 `ABC-`，从邮件追加 `123`，一次把 `ABC-123` 粘贴到搜索框或表单里。
- **给消息或问题单收集引用。** 从文档选一小段，再从浏览器补一个编号。拼接处没有额外空格或换行，需要标点时可以把标点一起选中。
- **把不同目录的附件收在一起。** 在「下载」里复制一份 PDF，再从另一个 Finder 或文件资源管理器窗口追加截图，一次粘贴到报告文件夹。
- **整理交接资料。** 在一个项目目录复制图纸，再到另一个目录追加参考资料文件夹，最后统一粘贴到交接目录。

## 怎么用

| 操作 | macOS | Windows |
| --- | --- | --- |
| 复制第一段或第一批 | `⌘C` | `Ctrl+C` |
| 追加当前选中内容 | `⌥⌘C`（建议绑定） | `Ctrl+Alt+C` |
| 一次粘贴 | `⌘V` | `Ctrl+V` |

1. **文字。** 复制第一段，在另一个文档或窗口选中下一段，按追加快捷键。可以重复追加，最后回到目标输入框粘贴。
2. **文件。** 在 Finder 或文件资源管理器中复制第一批文件或文件夹。切换窗口，选中下一批并追加。打开目标文件夹，一次粘贴。

文字以纯文本粘贴，接缝处的空格和换行会被去掉，段内原有的空白会保留。同一路径的文件只保留一份。文字和文件分开追加，用普通复制即可开始新的一组。

## 安装和构建

### macOS

需要 Raycast、Node.js 22.14 或更新版本、npm，以及 Xcode 命令行工具或 Xcode。克隆仓库后，在根目录运行：

```sh
npm ci
npm run dev
```

在 Raycast 设置里打开 **Clipboard Append**，通过 **Add Hotkey** 给 **Append Selection to Clipboard** 绑定 `⌥⌘C`。如果系统提示 Raycast 需要读取选中内容的权限，按提示操作。使用 `npm run typecheck` 和 `npm run build` 检查构建。

### Windows

从 [GitHub Releases](https://github.com/NICKLNGN/clipboard-append/releases) 下载对应的 ZIP。Intel 或 AMD 电脑用 x64，Windows on Arm 用 ARM64。解压后查看运行时许可证，再双击其中的 EXE。程序在任务栏通知区域运行，可通过托盘图标退出。当前 EXE 未签名，构建和合并逻辑已验证，Windows 桌面上的快捷键到粘贴流程待实测。

使用 .NET 10 SDK 从源码构建：

```sh
dotnet publish windows/ClipboardAppend.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:EnableCompressionInSingleFile=true -p:DebugType=none
```

把 `win-x64` 换成 `win-arm64` 即可构建 ARM64 版。应用通过标准的 `Ctrl+C` 读取选区，Windows 可能会在以管理员身份运行的应用中拦截该操作。

## 联系

项目咨询或合作请发邮件至 [hzl0068@outlook.com](mailto:hzl0068@outlook.com)。Bug 和功能建议请[提交 GitHub Issue](https://github.com/NICKLNGN/clipboard-append/issues/new)。

## 许可证

项目采用 [MIT 许可证](../LICENSE)。Windows 自包含包内的 .NET 组件附有[独立的许可证和第三方声明](../windows/licenses/README.md)。
