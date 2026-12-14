# Clipboard Append

一个 macOS Raycast 扩展。把选中的文字或 Finder 中的文件追加到系统剪贴板，用普通的 `⌘V` 一次粘贴。

Windows 版为独立应用，支持同样的文字和文件追加。参见 [Windows 使用说明](windows/README.md)。

## 安装

需要 macOS、Raycast、Node.js 22.14+、npm，以及 Xcode Command Line Tools 或 Xcode（用于编译文件剪贴板助手）。

```sh
npm ci
npm run dev
```

在 Raycast 搜索 **Append Selection to Clipboard**，按 `⌘K` 打开操作菜单，选择 **Configure Command → Set Hotkey**，录入全局快捷键，例如 `⌥⌘C`。首次运行时，如 macOS 或 Raycast 提示授予权限，按提示操作。

## 使用

1. 选中第一段文字，按 `⌘C`。
2. 在当前窗口或另一个 App 选中第二段文字，按追加快捷键。可重复追加更多段。
3. 回到目标窗口，按 `⌘V`。想开始新的一组时，按普通的 `⌘C`。

两段文字直接拼接。比如先复制「你好」，再追加「世界」，一次粘贴得到「你好世界」。拼接处会去掉前一段末尾和后一段开头的空格、换行等空白，段内的空白照常保留。剪贴板没有可读文本时，命令按原样复制选区。合并结果是纯文本，命令只在触发时读取剪贴板和选区。

### 追加文件和文件夹

1. 在 Finder 里选中第一批文件或文件夹，按 `⌘C`。
2. 在同一个 Finder 窗口或另一个窗口选中下一批，按同一个追加快捷键。
3. 打开目标文件夹，按 `⌘V` 一次粘贴。重复选中同一路径只会保留一份。

文件模式会写入 Finder 可直接粘贴的文件项。剪贴板里没有文件时，从当前选中的文件开始一组。

## 开发

```sh
npm run typecheck
npm run build
```
