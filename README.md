# Clipboard Append

**English** · [简体中文](docs/README.zh-CN.md) · [日本語](docs/README.ja.md) · [Español](docs/README.es.md)

Copy the first selection, add more from other windows, then paste once. Clipboard Append works as a **Raycast extension on macOS** and a **standalone tray app on Windows**.

## What you can do

- **Join text from different documents or windows.** Copy `ABC-` from a PDF, append `123` from an email, and paste `ABC-123` into a search box or form.
- **Gather bits of text for a message or issue.** Collect a short quote from a document and a reference from a browser tab. The join adds no spaces or newlines, so include punctuation in your selection when you want it between snippets.
- **Collect attachments from different folders.** Copy a PDF from Downloads, append a screenshot from another folder, and paste both into a folder for the report.
- **Assemble a handoff from several project locations.** Copy drawings from one window, append a folder of reference files from another, and paste the whole batch into a handoff folder.

## How to use it

| Action | macOS | Windows |
| --- | --- | --- |
| Start a new group | `⌘C` | `Ctrl+C` |
| Append another selection | `⌥⌘C` (suggested binding) | `Ctrl+Alt+C` |
| Paste the group | `⌘V` | `Ctrl+V` |

1. **Text:** Copy the first snippet, select text in another document or window, and press the append shortcut. Repeat as needed, then paste into your destination.
2. **Files:** In Finder or File Explorer, copy the first batch of files or folders. Select the next batch in the same or a different window and press append. Open the destination folder and paste once.

Text is pasted as plain text. Spaces and line breaks at the join are removed, while whitespace inside each snippet is preserved. File batches keep one entry per source path. Use text and files in separate groups. A regular copy starts a fresh group.

## Install or build

### macOS

Install Raycast, Node.js 22.14 or newer, npm, and Xcode Command Line Tools or Xcode. Clone the repo and run from its root:

```sh
npm ci
npm run dev
```

In Raycast Settings, open **Clipboard Append** and assign `⌥⌘C` to **Append Selection to Clipboard** using **Add Hotkey**. Follow any macOS permission prompt for Raycast to read selections. To check a build, run `npm run typecheck` and `npm run build`.

### Windows

Download the x64 ZIP for Intel or AMD, or the ARM64 ZIP for Windows on Arm, from [GitHub Releases](https://github.com/NICKLNGN/clipboard-append/releases). Extract it, review the included runtime license, and run the EXE from Windows. It stays in the notification area, where you can quit it. The current executables are unsigned. Build and merge logic have been checked, but the full shortcut-to-paste flow is still awaiting a Windows desktop test.

To build from source with the .NET 10 SDK:

```sh
dotnet publish windows/ClipboardAppend.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:EnableCompressionInSingleFile=true -p:DebugType=none
```

Use `win-arm64` for ARM64. The Windows app uses standard `Ctrl+C` to capture the selection. Windows may block this in applications running as administrator.

## Contact

For project inquiries and collaborations, email [hzl0068@outlook.com](mailto:hzl0068@outlook.com). To report a bug or suggest a feature, [open a GitHub issue](https://github.com/NICKLNGN/clipboard-append/issues/new).

## License

Clipboard Append is licensed under [MIT](LICENSE). The self-contained Windows builds include [separate .NET licenses and notices](windows/licenses/README.md).
