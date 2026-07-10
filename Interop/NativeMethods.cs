using System.Runtime.InteropServices;

namespace HydrationAssistant.Interop
{
    /// <summary>
    /// Win32 helpers that make the overlay stay on top of every window and never steal
    /// keyboard focus while the user is typing.
    /// </summary>
    internal static class NativeMethods
    {
        public const int GWL_EXSTYLE = -20;

        public const int WS_EX_TOPMOST = 0x00000008;
        public const int WS_EX_TOOLWINDOW = 0x00000080; // keep out of Alt-Tab / taskbar
        public const int WS_EX_TRANSPARENT = 0x00000020; // click-through
        public const int WS_EX_NOACTIVATE = 0x08000000;  // never receive focus

        public static readonly IntPtr HWND_TOPMOST = new(-1);

        public const uint SWP_NOSIZE = 0x0001;
        public const uint SWP_NOMOVE = 0x0002;
        public const uint SWP_NOACTIVATE = 0x0010;
        public const uint SWP_SHOWWINDOW = 0x0040;

        [DllImport("user32.dll", SetLastError = true)]
        public static extern int GetWindowLong(IntPtr hWnd, int nIndex);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);

        [DllImport("user32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool SetWindowPos(
            IntPtr hWnd, IntPtr hWndInsertAfter, int x, int y, int cx, int cy, uint uFlags);
    }
}
