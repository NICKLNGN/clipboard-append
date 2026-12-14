# Clipboard Append

[English](../README.md) · [简体中文](README.zh-CN.md) · **日本語** · [Español](README.es.md)

最初の選択をコピーし、別のウィンドウから必要なものを追加して、最後にまとめて貼り付けます。macOS 版は **Raycast 拡張機能**、Windows 版は**通知領域に常駐するアプリ**です。

## 活用例

- **別々の文書にある文字列をつなぐ。** PDF から `ABC-` をコピーし、メールから `123` を追加して、検索欄やフォームに `ABC-123` を貼り付けます。
- **メッセージや課題に使う引用を集める。** 文書の一節とブラウザーで見つけた参照番号をまとめます。つなぎ目に空白や改行は入らないため、区切りに必要な句読点は選択範囲に含めてください。
- **複数のフォルダーから添付ファイルを集める。** ダウンロードフォルダーの PDF に、別のウィンドウのスクリーンショットを追加し、レポート用のフォルダーにまとめて貼り付けます。
- **引き継ぎ資料を用意する。** あるプロジェクトフォルダーの図面と、別の場所にある参考資料のフォルダーを選び、引き継ぎ用のフォルダーへまとめてコピーします。

## 使い方

| 操作 | macOS | Windows |
| --- | --- | --- |
| 新しいグループの先頭をコピー | `⌘C` | `Ctrl+C` |
| 現在の選択を追加 | `⌥⌘C`（推奨の割り当て） | `Ctrl+Alt+C` |
| まとめて貼り付け | `⌘V` | `Ctrl+V` |

1. **テキスト。** 最初の文字列をコピーし、別の文書やウィンドウで次の文字列を選択して追加します。必要な回数だけ繰り返し、目的の場所に貼り付けます。
2. **ファイル。** Finder またはエクスプローラーで、最初のファイルやフォルダーをコピーします。同じウィンドウでも別のウィンドウでも、次の項目を選んで追加できます。目的のフォルダーで一度だけ貼り付けます。

テキストはプレーンテキストとして貼り付けられます。つなぎ目の空白と改行は取り除かれ、各断片の内部にある空白は保持されます。ファイルは同じパスにつき一件だけ追加されます。テキストとファイルは別々のグループとして扱います。通常のコピーで新しいグループを開始できます。

## インストールとビルド

### macOS

Raycast、Node.js 22.14 以降、npm、Xcode Command Line Tools または Xcode が必要です。リポジトリをクローンし、ルートで実行します。

```sh
npm ci
npm run dev
```

Raycast の設定で **Clipboard Append** を開き、**Append Selection to Clipboard** の **Add Hotkey** で `⌥⌘C` を割り当てます。選択内容を読み取る権限が求められたら、macOS の案内に従ってください。ビルドの確認は `npm run typecheck` と `npm run build` で行えます。

### Windows

[GitHub Releases](https://github.com/NICKLNGN/clipboard-append/releases) から、Intel・AMD の PC には x64 版、Windows on Arm には ARM64 版の ZIP をダウンロードします。解凍して同梱のランタイムのライセンスを確認し、EXE を起動します。終了は通知領域のアイコンから行えます。現在の EXE は未署名です。ビルドと結合処理は確認済みで、ショートカットから実際の貼り付けまでの Windows デスクトップ検証は未実施です。

ソースからビルドするには .NET 10 SDK を使用します。

```sh
dotnet publish windows/ClipboardAppend.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:EnableCompressionInSingleFile=true -p:DebugType=none
```

ARM64 版は `win-arm64` を指定します。Windows 版は標準の `Ctrl+C` で選択内容を取得します。管理者として実行中のアプリでは Windows がこの操作を制限する場合があります。

## お問い合わせ

プロジェクトに関するお問い合わせや協業のご相談は [hzl0068@outlook.com](mailto:hzl0068@outlook.com) へ。バグ報告や機能の提案は [GitHub Issue](https://github.com/NICKLNGN/clipboard-append/issues/new) で受け付けています。

## ライセンス

Clipboard Append は [MIT ライセンス](../LICENSE)が適用されます。Windows の自己完結型ビルドには、同梱の .NET 向けに[個別のライセンスと通知](../windows/licenses/README.md)が含まれます。
