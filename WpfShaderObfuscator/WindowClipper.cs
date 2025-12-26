using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;

namespace WpfShaderObfuscator
{
    public static class WindowClipper
    {
        public static void ClipToRounded(Window window, double cornerRadius)
        {
            var hwnd = new WindowInteropHelper(window).Handle;
            var source = PresentationSource.FromVisual(window);

            if (source?.CompositionTarget == null) return;

            // 1. Obtener escala de DPI (Importante para pantallas 125% o 150%)
            double dpiX = source.CompositionTarget.TransformToDevice.M11;
            double dpiY = source.CompositionTarget.TransformToDevice.M22;

            // 2. Calcular píxeles físicos
            // Usamos 'Ceiling' para asegurar que cubra todo
            int width = (int)Math.Ceiling(window.ActualWidth * dpiX);
            int height = (int)Math.Ceiling(window.ActualHeight * dpiY);

            // El radio del elipse de corte (Diámetro = Radio * 2)
            int diameter = (int)(cornerRadius * dpiX * 2);

            // 3. Crear la región redondeada
            // CreateRoundRectRgn(x1, y1, x2, y2, ancho_curva, alto_curva)
            IntPtr hRgn = CreateRoundRectRgn(0, 0, width + 1, height + 1, diameter, diameter);

            // 4. Aplicar el corte
            SetWindowRgn(hwnd, hRgn, true);
        }

        [DllImport("gdi32.dll")]
        private static extern IntPtr CreateRoundRectRgn(int nLeftRect, int nTopRect, int nRightRect, int nBottomRect, int nWidthEllipse, int nHeightEllipse);

        [DllImport("user32.dll")]
        private static extern int SetWindowRgn(IntPtr hWnd, IntPtr hRgn, bool bRedraw);
    }
}