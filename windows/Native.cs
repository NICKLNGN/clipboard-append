using System.Runtime.InteropServices;

namespace ClipboardAppend;

internal static class Native
{
    internal const int HotkeyMessage = 0x0312;
    internal const uint CtrlAltNoRepeat = 0x4003;
    internal const ushort Control = 0x11;
    internal const ushort Alt = 0x12;
    internal const ushort Shift = 0x10;
    internal const ushort C = 0x43;

    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static extern bool RegisterHotKey(nint window, int id, uint modifiers, uint key);

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static extern bool UnregisterHotKey(nint window, int id);

    [DllImport("user32.dll")]
    internal static extern nint GetForegroundWindow();

    [DllImport("user32.dll")]
    internal static extern nint GetClipboardOwner();

    [DllImport("user32.dll")]
    internal static extern uint GetClipboardSequenceNumber();

    [DllImport("user32.dll")]
    private static extern short GetAsyncKeyState(int key);

    [DllImport("user32.dll")]
    private static extern uint SendInput(uint count, Input[] inputs, int size);

    internal static bool CopyKeysAreDown() =>
        GetAsyncKeyState(Control) < 0 || GetAsyncKeyState(Alt) < 0 ||
        GetAsyncKeyState(Shift) < 0 || GetAsyncKeyState(C) < 0;

    internal static bool SendCopy()
    {
        Input[] inputs = [Key(Control), Key(C), Key(C, release: true), Key(Control, release: true)];
        uint sent = SendInput((uint)inputs.Length, inputs, Marshal.SizeOf<Input>());
        if (sent == 1 || sent == 2 || sent == 3)
        {
            Input[] release = [Key(C, release: true), Key(Control, release: true)];
            SendInput((uint)release.Length, release, Marshal.SizeOf<Input>());
        }

        return sent == inputs.Length;
    }

    private static Input Key(ushort key, bool release = false) => new()
    {
        Type = 1,
        Data = new InputData { Keyboard = new KeyboardInput { Key = key, Flags = release ? 2u : 0u } },
    };

    [StructLayout(LayoutKind.Sequential)]
    private struct Input
    {
        public uint Type;
        public InputData Data;
    }

    [StructLayout(LayoutKind.Explicit)]
    private struct InputData
    {
        [FieldOffset(0)] public KeyboardInput Keyboard;
        // INPUT uses a union whose native size is determined by MOUSEINPUT.
        [FieldOffset(0)] public MouseInput Mouse;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct KeyboardInput
    {
        public ushort Key;
        public ushort ScanCode;
        public uint Flags;
        public uint Time;
        public nuint ExtraInfo;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct MouseInput
    {
        public int X;
        public int Y;
        public uint Data;
        public uint Flags;
        public uint Time;
        public nuint ExtraInfo;
    }
}
