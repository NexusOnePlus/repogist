using System;
using System.Windows;
using System.Windows.Input;

namespace WpfShaderObfuscator
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        protected override void OnSourceInitialized(EventArgs e)
        {
            base.OnSourceInitialized(e);

            // 1. Activar tu clase WindowBlur (AccentState=3, sin flags)
            // Asegúrate de que en tu WindowBlur.cs tengas: accent.AccentState = 3;
            WindowBlur.EnableBlur(this);

            // 2. Aplicar recorte inicial
            ApplyClipping();
        }

        protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
        {
            base.OnRenderSizeChanged(sizeInfo);
            // Re-calcular el corte si algo cambia
            ApplyClipping();
        }

        private void ApplyClipping()
        {
            // 40 es el radio que pusimos en el XAML
            WindowClipper.ClipToRounded(this, 40);
        }

        // Mover la ventana con el mouse
        protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
        {
            base.OnMouseLeftButtonDown(e);
            try { DragMove(); } catch { }
        }

        private void Button_Click(object sender, RoutedEventArgs e) => Close();
    }
}