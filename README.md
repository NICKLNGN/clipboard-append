# Clipboard Append

一个 macOS Raycast 扩展。把当前选中的文字追加到系统剪贴板，用普通的 `⌘V` 一次粘贴。

## 安装

需要 macOS、Raycast、Node.js 22.14+ 和 npm。

```sh
npm ci
npm run dev
```

在 Raycast 搜索 **Append Selection to Clipboard**，按 `⌘K` 打开操作菜单，选择 **Configure Command → Set Hotkey**，录入全局快捷键，例如 `⌥⌘C`。首次运行时，如 macOS 或 Raycast 提示授予权限，按提示操作。

## 使用

1. 选中第一段文字，按 `⌘C`。
2. 在当前窗口或另一个 App 选中第二段文字，按追加快捷键。可重复追加更多段。
3. 回到目标窗口，按 `⌘V`。想开始新的一组时，按普通的 `⌘C`。

默认以换行分隔。**Raycast Settings → Extensions → Clipboard Append** 可改成空行、空格或直接拼接。剪贴板没有可读文本时，命令直接复制选中的文字。合并结果是纯文本，命令只在触发时读取剪贴板和选区。

## 开发

```sh
npm run typecheck
npm run build
```
