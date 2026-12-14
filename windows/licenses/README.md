# Windows release licenses and third-party notices

The [project MIT license](../../LICENSE) covers Clipboard Append's own code and documentation. The self-contained Windows executables also contain Microsoft .NET components. Before running an executable, read the [Microsoft .NET Library License](dotnet-10.0.16/DOTNET-LIBRARY-LICENSE.txt) for the bundled runtime. The .NET components retain their own license terms.

The Windows v1.0.0 x64 and ARM64 bundles both contain the .NET 10.0.16 runtime and Windows Desktop runtime for Windows Forms. Their single-file hosts also come from the .NET 10.0.16 host packs.

| Files | Source |
| --- | --- |
| `DOTNET-LIBRARY-LICENSE.txt` and `DOTNET-RUNTIME-THIRD-PARTY-NOTICES.txt` | `LICENSE.txt` and `ThirdPartyNotices.txt` in Microsoft's [.NET 10.0.16 Windows runtime distribution](https://github.com/dotnet/core/blob/main/release-notes/10.0/10.0.16/10.0.16.md) |
| `DOTNET-RUNTIME-PACK-MIT.txt` and `DOTNET-RUNTIME-PACK-THIRD-PARTY-NOTICES.txt` | The original `LICENSE.TXT` and `THIRD-PARTY-NOTICES.TXT` in the Microsoft.NETCore.App.Runtime and Microsoft.NETCore.App.Host 10.0.16 NuGet packages for win-x64 and win-arm64. The two architectures and the two package types carry the same copies. |
| `DOTNET-WINDOWSDESKTOP-PACK-MIT.txt` | `LICENSE` from the Microsoft.WindowsDesktop.App.Runtime 10.0.16 NuGet packages for win-x64 and win-arm64 |
| `WINFORMS-THIRD-PARTY-NOTICES.txt` | The [Windows Forms notices](https://github.com/dotnet/dotnet/blob/70751fcf866e05a69b085a8d9e233b5da81aef80/src/winforms/THIRD-PARTY-NOTICES.TXT) from the source revision identified by the 10.0.16 Windows Desktop runtime packs |

Each release ZIP includes the project license and the notices above. Keep the notices with the executables when redistributing them. When updating the .NET runtime, refresh the documents to match the versions actually bundled. See [Microsoft's license information for .NET on Windows](https://github.com/dotnet/core/blob/main/license-information-windows.md).
