using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Effects;

namespace WpfShaderObfuscator
{
    public class ObfuscateEffect : ShaderEffect
    {
        private static PixelShader _pixelShader = new PixelShader();

        static ObfuscateEffect()
        {
            // Cargamos el shader compilado desde los recursos del ensamblado
            _pixelShader.UriSource = new Uri("pack://application:,,,/Shaders/Obfuscate.ps");
        }

        public ObfuscateEffect()
        {
            this.PixelShader = _pixelShader;
            this.UpdateShaderValue(InputProperty);
            this.UpdateShaderValue(TextureWidthProperty);
            this.UpdateShaderValue(TextureHeightProperty);
            this.UpdateShaderValue(BlurAmountProperty);
        }

        // Input (s0): La imagen visual del elemento
        public static readonly DependencyProperty InputProperty = ShaderEffect.RegisterPixelShaderSamplerProperty(
            "Input", typeof(ObfuscateEffect), 0);

        public Brush Input
        {
            get => (Brush)GetValue(InputProperty);
            set => SetValue(InputProperty, value);
        }

        // Width (c0)
        public static readonly DependencyProperty TextureWidthProperty = DependencyProperty.Register(
            "TextureWidth", typeof(double), typeof(ObfuscateEffect),
            new UIPropertyMetadata(500.0, PixelShaderConstantCallback(0)));

        public double TextureWidth
        {
            get => (double)GetValue(TextureWidthProperty);
            set => SetValue(TextureWidthProperty, value);
        }

        // Height (c1)
        public static readonly DependencyProperty TextureHeightProperty = DependencyProperty.Register(
            "TextureHeight", typeof(double), typeof(ObfuscateEffect),
            new UIPropertyMetadata(500.0, PixelShaderConstantCallback(1)));

        public double TextureHeight
        {
            get => (double)GetValue(TextureHeightProperty);
            set => SetValue(TextureHeightProperty, value);
        }

        // Amount (c2)
        public static readonly DependencyProperty BlurAmountProperty = DependencyProperty.Register(
            "BlurAmount", typeof(double), typeof(ObfuscateEffect),
            new UIPropertyMetadata(4.0, PixelShaderConstantCallback(2)));

        public double BlurAmount
        {
            get => (double)GetValue(BlurAmountProperty);
            set => SetValue(BlurAmountProperty, value);
        }
    }
}