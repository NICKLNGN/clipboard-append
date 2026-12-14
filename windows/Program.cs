using System.ComponentModel;

namespace ClipboardAppend;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        using var instance = new Mutex(true, @"Local\ClipboardAppend", out bool firstInstance);
        if (!firstInstance)
        {
            return;
        }

        ApplicationConfiguration.Initialize();
        try
        {
            using var context = new AppendContext();
            Application.Run(context);
        }
        catch (Win32Exception)
        {
            MessageBox.Show("无法注册 Ctrl+Alt+C。请关闭占用这个快捷键的程序，再打开 Clipboard Append。",
                "Clipboard Append", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
