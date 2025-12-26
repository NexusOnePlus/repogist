using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;

namespace WpfShaderObfuscator
{
    public static class WindowBlur
    {
        public static void EnableBlur(Window window)
        {
            var windowHelper = new WindowInteropHelper(window);
            var accent = new AccentPolicy();
            
            // VALORES PARA JUGAR:
            // 3 = ACCENT_ENABLE_BLURBEHIND (Blur clásico estilo Aero/Windows 7)
            // 4 = ACCENT_ENABLE_ACRYLICBLURBEHIND (Acrylic estilo Windows 10/11)
            accent.AccentState = AccentState.ACCENT_ENABLE_BLURBEHIND;

            // Si usas Acrylic (4), necesitas poner un color aquí (AABBGGRR)
            accent.GradientColor = 0x01FFFFFF;

            var accentStructSize = Marshal.SizeOf(accent);
         //   accent.AccentFlags = 2;
            var data = new WindowCompositionAttributeData();
            data.Attribute = WindowCompositionAttribute.WCA_ACCENT_POLICY;
            data.SizeOfData = accentStructSize;

            var accentPtr = Marshal.AllocHGlobal(accentStructSize);
            Marshal.StructureToPtr(accent, accentPtr, false);

            data.Data = accentPtr;

            SetWindowCompositionAttribute(windowHelper.Handle, ref data);

            Marshal.FreeHGlobal(accentPtr);
        }

        [DllImport("user32.dll")]
        internal static extern int SetWindowCompositionAttribute(IntPtr hwnd, ref WindowCompositionAttributeData data);

        [StructLayout(LayoutKind.Sequential)]
        internal struct WindowCompositionAttributeData
        {
            public WindowCompositionAttribute Attribute;
            public IntPtr Data;
            public int SizeOfData;
        }

        internal enum WindowCompositionAttribute
        {
            WCA_ACCENT_POLICY = 19
        }

        internal enum AccentState
        {
            ACCENT_DISABLED = 0,
            ACCENT_ENABLE_GRADIENT = 1,
            ACCENT_ENABLE_TRANSPARENTGRADIENT = 2,
            ACCENT_ENABLE_BLURBEHIND = 3,        // <--- Aero Glass
            ACCENT_ENABLE_ACRYLICBLURBEHIND = 4, // <--- Acrylic (Win 10+)
            ACCENT_INVALID_STATE = 5
        }

        [StructLayout(LayoutKind.Sequential)]
        internal struct AccentPolicy
        {
            public AccentState AccentState;
            public int AccentFlags;
            public int GradientColor;
            public int AnimationId;
        }
    }
}