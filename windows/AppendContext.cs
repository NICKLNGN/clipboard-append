using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace ClipboardAppend;

internal sealed class AppendContext : ApplicationContext
{
    private readonly HotkeyWindow hotkey;
    private readonly ContextMenuStrip menu;
    private readonly NotifyIcon tray;
    private bool appending;

    internal AppendContext()
    {
        hotkey = new HotkeyWindow(Append);
        menu = new ContextMenuStrip();
        menu.Items.Add("退出 Clipboard Append", null, (_, _) => ExitThread());
        tray = new NotifyIcon
        {
            Icon = SystemIcons.Application,
            Text = "Clipboard Append (Ctrl+Alt+C)",
            ContextMenuStrip = menu,
            Visible = true,
        };
    }

    private async void Append()
    {
        if (appending)
        {
            return;
        }

        appending = true;
        try
        {
            await AppendAsync();
        }
        catch (Exception error) when (error is ExternalException or System.IO.IOException or ArgumentException)
        {
            // The clipboard or source window can become unavailable while copying.
        }
        finally
        {
            appending = false;
        }
    }

    private static async Task AppendAsync()
    {
        nint sourceWindow = Native.GetForegroundWindow();
        var keyWait = Stopwatch.StartNew();
        while (Native.CopyKeysAreDown() && keyWait.ElapsedMilliseconds < 2000)
        {
            await Task.Delay(12);
        }

        if (sourceWindow == 0 || sourceWindow != Native.GetForegroundWindow() || Native.CopyKeysAreDown())
        {
            return;
        }

        IDataObject? original = Clipboard.GetDataObject();
        ClipboardGroup previous = ReadGroup(original);
        uint originalSequence = Native.GetClipboardSequenceNumber();
        nint originalOwner = Native.GetClipboardOwner();
        if (sourceWindow != Native.GetForegroundWindow() || !Native.SendCopy())
        {
            return;
        }

        var copyWait = Stopwatch.StartNew();
        uint? unsupportedSequence = null;
        while (copyWait.ElapsedMilliseconds < 1100)
        {
            await Task.Delay(15);
            if (sourceWindow != Native.GetForegroundWindow())
            {
                return;
            }

            uint sequence = Native.GetClipboardSequenceNumber();
            nint owner = Native.GetClipboardOwner();
            if (sequence == originalSequence && owner == originalOwner)
            {
                continue;
            }

            ClipboardGroup copied = ReadGroup(Clipboard.GetDataObject());
            // Rendering a delayed format can update the sequence number. Check it again before replacing it.
            uint renderedSequence = Native.GetClipboardSequenceNumber();
            if (owner != Native.GetClipboardOwner() || sequence != renderedSequence)
            {
                continue;
            }

            if (copied.Files.Length == 0 && string.IsNullOrEmpty(copied.Text))
            {
                // Give the source time to finish a multi-step clipboard write.
                unsupportedSequence = renderedSequence;
                continue;
            }

            if (sourceWindow == Native.GetForegroundWindow() && renderedSequence == Native.GetClipboardSequenceNumber())
            {
                WriteGroup(ClipboardGroup.Join(previous, copied));
            }

            return;
        }

        // A copy of an unsupported format may already have replaced the original contents.
        if (sourceWindow == Native.GetForegroundWindow() &&
            unsupportedSequence == Native.GetClipboardSequenceNumber())
        {
            if (original is null)
            {
                Clipboard.Clear();
            }
            else
            {
                Clipboard.SetDataObject(original, true, 5, 15);
            }
        }
    }

    private static ClipboardGroup ReadGroup(IDataObject? data)
    {
        if (data?.GetData(DataFormats.FileDrop, autoConvert: false) is string[] { Length: > 0 } files)
        {
            return new(null, files);
        }

        return new(data?.GetData(DataFormats.UnicodeText, autoConvert: true) as string, []);
    }

    private static void WriteGroup(ClipboardGroup group)
    {
        var result = new DataObject();
        if (group.Files.Length > 0)
        {
            var paths = new StringCollection();
            paths.AddRange(group.Files);
            result.SetFileDropList(paths);
            // DROPEFFECT_COPY as a little-endian DWORD for File Explorer.
            result.SetData("Preferred DropEffect", false, new MemoryStream([1, 0, 0, 0]));
        }
        else
        {
            result.SetText(group.Text ?? "", TextDataFormat.UnicodeText);
        }

        Clipboard.SetDataObject(result, true, 5, 15);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            tray.Dispose();
            menu.Dispose();
            hotkey.Dispose();
        }

        base.Dispose(disposing);
    }

    private sealed class HotkeyWindow : NativeWindow, IDisposable
    {
        private const int HotkeyId = 1;
        private readonly Action onHotkey;

        internal HotkeyWindow(Action onHotkey)
        {
            this.onHotkey = onHotkey;
            CreateHandle(new CreateParams { Parent = (nint)(-3) }); // HWND_MESSAGE
            if (!Native.RegisterHotKey(Handle, HotkeyId, Native.CtrlAltNoRepeat, Native.C))
            {
                int error = Marshal.GetLastWin32Error();
                DestroyHandle();
                throw new Win32Exception(error);
            }
        }

        protected override void WndProc(ref Message message)
        {
            if (message.Msg == Native.HotkeyMessage && message.WParam == HotkeyId)
            {
                onHotkey();
                return;
            }

            base.WndProc(ref message);
        }

        public void Dispose()
        {
            Native.UnregisterHotKey(Handle, HotkeyId);
            DestroyHandle();
        }
    }
}
