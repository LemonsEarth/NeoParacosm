sampler uImage0 : register(s0);
sampler uImage1 : register(s1);
float2 uScreenPosition;
float2 uScreenResolution;
float2 worldSize;
float3 uColor;
float uTime;
float uIntensity;
float uProgress;
float2 uImageSize0;
float2 uImageSize1;

float4 JungleNoiseShader(float4 sampleColor : COLOR0, float2 coords : TEXCOORD0, float4 position : SV_Position) : COLOR0
{
    float4 baseColor = tex2D(uImage0, coords);
    float2 ratio = uScreenResolution / uImageSize1;
    float2 noiseCoords = uScreenPosition / worldSize;
    float4 noiseColor = tex2D(uImage1, coords * 0.03 * ratio + noiseCoords);

    float mul = saturate((noiseColor.r - 0.5) * 6 + 1);
    float4 result = baseColor * mul;
    return result;
}

technique Tech1
{
    pass JungleNoiseShader
    {
        PixelShader = compile ps_2_0 JungleNoiseShader();
    }
}