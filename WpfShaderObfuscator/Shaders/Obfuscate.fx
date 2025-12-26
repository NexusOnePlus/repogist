// Registro s0 es siempre la textura del elemento UI
sampler2D input : register(s0);

// Parámetros desde C# (registros constantes)
float width : register(c0);  // Ancho del elemento
float height : register(c1); // Alto del elemento
float amount : register(c2); // Cantidad de desenfoque

float4 main(float2 uv : TEXCOORD) : COLOR
{
    float4 color = 0;
    
    // Calculamos el tamaño del texel
    float2 texel = float2(1.0 / width, 1.0 / height);
    
    // Hacemos un loop simple para promediar pixeles vecinos (Box Blur simplificado)
    // Para mayor ofuscación, aumentamos el rango.
    // NOTA: Los loops en PS_2_0 son limitados, mantenemos esto simple.
    
    int samples = 0;
    int range = (int)amount; 
    
    // Limitamos el rango para no matar la GPU en shaders simples
    if (range > 10) range = 10; 
    if (range < 1) range = 1;

    for (int x = -range; x <= range; x++)
    {
        for (int y = -range; y <= range; y++)
        {
            float2 offset = float2(x, y) * texel;
            color += tex2D(input, uv + offset);
            samples++;
        }
    }
    
    return color / samples;
}