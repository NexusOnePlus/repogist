using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;

namespace WpfShaderObfuscator
{
    public static class DwmHelper
    {
        public static void EnableBlurBehind(Window window)
        {
            var helper = new WindowInteropHelper(window);
            var hwnd = helper.Handle;
            var source = HwndSource.FromHwnd(hwnd);

            // Poner el fondo de WPF en transparente real
            window.Background = Brushes.Transparent;
            source.CompositionTarget.BackgroundColor = Colors.Transparent;

            // 1. Definir márgenes negativos para extender el marco de vidrio a toda la ventana
            var margins = new MARGINS { cxLeftWidth = -1, cxRightWidth = -1, cyTopHeight = -1, cyBottomHeight = -1 };

            // 2. Llamar a la API de DWM
            DwmExtendFrameIntoClientArea(hwnd, ref margins);
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct MARGINS
        {
            public int cxLeftWidth;
            public int cxRightWidth;
            public int cyTopHeight;
            public int cyBottomHeight;
        }

        [DllImport("dwmapi.dll")]
        private static extern int DwmExtendFrameIntoClientArea(IntPtr hwnd, ref MARGINS pMarInset);
    }
}