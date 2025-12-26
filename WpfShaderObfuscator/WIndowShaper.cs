using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;

namespace WpfShaderObfuscator
{
    public static class WindowShaper
    {
        // Opciones para Windows 11
        public enum DWM_WINDOW_CORNER_PREFERENCE
        {
            DWMWCP_DEFAULT = 0,
            DWMWCP_DONOTROUND = 1,
            DWMWCP_ROUND = 2,        // Redondeo estándar
            DWMWCP_ROUNDSMALL = 3    // Redondeo pequeño
        }

        public static void RoundCorners(Window window)
        {
            var hwnd = new WindowInteropHelper(window).Handle;

            // Intentamos usar la API moderna de Windows 11 (DWM)
            // Esto recorta el Blur y el borde suavemente.
            var attribute = DWMWINDOWATTRIBUTE.DWMWA_WINDOW_CORNER_PREFERENCE;
            var preference = DWM_WINDOW_CORNER_PREFERENCE.DWMWCP_ROUND;

            DwmSetWindowAttribute(hwnd, attribute, ref preference, sizeof(uint));
        }

        public enum DWMWINDOWATTRIBUTE
        {
            DWMWA_WINDOW_CORNER_PREFERENCE = 33
        }

        [DllImport("dwmapi.dll", PreserveSig = true)]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, DWMWINDOWATTRIBUTE attribute, ref DWM_WINDOW_CORNER_PREFERENCE pvAttribute, uint cbAttribute);
    }
}