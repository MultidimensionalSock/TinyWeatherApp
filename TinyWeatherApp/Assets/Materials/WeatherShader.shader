Shader "Weather/WeatherToon"
{
    Properties
    {
        _BaseMap            ("Texture", 2D)                       = "white" {}
        _BaseColor          ("Color", Color)                      = (0.5,0.5,0.5,1)

        [Header(Shadow Settings)]
        _ShadowStep         ("ShadowStep", Range(0, 1))           = 0.5
        _ShadowStepSmooth   ("ShadowStepSmooth", Range(0, 1))     = 0.04

        [Header(Specular Settings)]
        _SpecularStep       ("SpecularStep", Range(0, 1))         = 0.6
        _SpecularStepSmooth ("SpecularStepSmooth", Range(0, 1))   = 0.05
        [HDR]_SpecularColor ("SpecularColor", Color)              = (1,1,1,1)

        [Header(Weather Settings)]
        [KeywordEnum(Off, Snow, Rain)] _WeatherMode ("Weather Mode", Float) = 0
        _WeatherDirection      ("Weather Direction (3D)", Vector)        = (0,1,0,0)
        _WeatherSlopeThreshold ("Slope Threshold", Range(-1, 1))         = 0.55
        _WeatherAmount         ("Coverage Amount", Range(0, 1))          = 0.5
        _PatchSize             ("Patch Size", Range(0.05, 30))           = 4.0
        _WarpStrength          ("Drift Warp", Range(0, 2))               = 0.65
        _EdgeNoise             ("Edge Noise", Range(0, 1))               = 0.35
        _EdgeSoftness          ("Edge Softness", Range(0.005, 0.4))      = 0.08
        _WeatherOpacity        ("Opacity / Strength", Range(0, 1))       = 1.0

        [Header(Snow Overrides)]
        _SnowColour            ("Snow Colour", Color)                    = (1,1,1,1)
        _SnowShadowColour      ("Snow Shadow Tint", Color)               = (0.65,0.78,0.95,1)
        _SnowRimDarkness       ("Snow Edge Dampness", Range(0, 0.6))     = 0.18
        _SnowGlintStrength     ("Snow Sparkle", Range(0, 1))             = 0.25

        [Header(Rain Puddles and Wet Spots)]
        _PuddleTint               ("Puddle Tint", Color)                    = (0.72,0.80,0.86,1)
        _PuddleDarken             ("Puddle Darkening", Range(0, 0.85))      = 0.45
        _PuddleReflectBoost       ("Puddle Specular Boost", Range(0, 4))  = 1.8
        _PuddleFresnelStrength    ("Wet Sheen Fresnel", Range(0, 1.5))      = 0.45
        _PuddleReflectionStrength ("Env Reflection Strength", Range(0, 2))  = 0.9
        _PuddleSmoothness         ("Puddle Smoothness", Range(0, 1))        = 0.92
        _PuddleDistortion         ("Edge Ripple Distortion", Range(0, 0.3)) = 0.06

        [Header(Optional Box Probe Parallax)]
        [Toggle] _UseBoxProjection ("Use Box Projection", Float)          = 0
        _ProbePos                  ("Probe World Pos", Vector)              = (0,0,0,0)
        _ProbeBoxMin               ("Probe Box Min (World)", Vector)        = (-10,-5,-10,0)
        _ProbeBoxMax               ("Probe Box Max (World)", Vector)        = (10,10,10,0)

        [HideInInspector]_QueueOffset("_QueueOffset", Float) = 0
        [HideInInspector]_QueueControl("_QueueControl", Float) = -1
        [HideInInspector][NoScaleOffset]unity_Lightmaps("unity_Lightmaps", 2DArray) = "" {}
        [HideInInspector][NoScaleOffset]unity_LightmapsInd("unity_LightmapsInd", 2DArray) = "" {}
        [HideInInspector][NoScaleOffset]unity_ShadowMasks("unity_ShadowMasks", 2DArray) = "" {}
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" }

        Pass
        {
            Name "UniversalForward"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma prefer_hlslcc gles
            #pragma exclude_renderers d3d11_9x

            #pragma vertex vert
            #pragma fragment frag
            #pragma shader_feature_local _WEATHERMODE_OFF _WEATHERMODE_SNOW _WEATHERMODE_RAIN
            #pragma multi_compile _ _SHADOWS_SOFT
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fog
            #pragma multi_compile_instancing

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseColor;
                float  _ShadowStep;
                float  _ShadowStepSmooth;
                float  _SpecularStep;
                float  _SpecularStepSmooth;
                float4 _SpecularColor;

                float  _WeatherMode;
                float3 _WeatherDirection;
                float  _WeatherSlopeThreshold;
                float  _WeatherAmount;
                float  _PatchSize;
                float  _WarpStrength;
                float  _EdgeNoise;
                float  _EdgeSoftness;
                float  _WeatherOpacity;

                float4 _SnowColour;
                float4 _SnowShadowColour;
                float  _SnowRimDarkness;
                float  _SnowGlintStrength;

                float4 _PuddleTint;
                float  _PuddleDarken;
                float  _PuddleReflectBoost;
                float  _PuddleFresnelStrength;
                float  _PuddleReflectionStrength;
                float  _PuddleSmoothness;
                float  _PuddleDistortion;

                float  _UseBoxProjection;
                float3 _ProbePos;
                float3 _ProbeBoxMin;
                float3 _ProbeBoxMax;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
                float4 tangentOS  : TANGENT;
                float2 uv         : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct v2f
            {
                float2 uv           : TEXCOORD0;
                float3 normalWS     : TEXCOORD1;
                float3 positionWS   : TEXCOORD2;
                float4 shadowCoord  : TEXCOORD3;
                float4 fogCoord     : TEXCOORD4;
                float4 positionCS   : SV_POSITION;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            inline float Hash21(float2 p)
            {
                p = frac(p * float2(123.34, 456.21));
                p += dot(p, p + 45.32);
                return frac(p.x * p.y);
            }

            float ValueNoise(float2 p)
            {
                float2 i = floor(p);
                float2 f = frac(p);
                float2 u = f * f * (3.0 - 2.0 * f);

                float a = Hash21(i);
                float b = Hash21(i + float2(1.0, 0.0));
                float c = Hash21(i + float2(0.0, 1.0));
                float d = Hash21(i + float2(1.0, 1.0));

                return lerp(lerp(a, b, u.x), lerp(c, d, u.x), u.y);
            }

            float Fbm2D(float2 p)
            {
                float sum = 0.0;
                sum += ValueNoise(p * 1.0) * 0.55;
                sum += ValueNoise(p * 2.03) * 0.30;
                sum += ValueNoise(p * 4.07) * 0.15;
                return sum;
            }

            float TriplanarFbm(float3 worldPos, float3 normalWS, float scale, float offset)
            {
                float3 blend = pow(abs(normalWS), 4.0);
                blend /= max(blend.x + blend.y + blend.z, 0.0001);

                float nX = Fbm2D(worldPos.zy * scale + offset);
                float nY = Fbm2D(worldPos.xz * scale + offset * 1.37);
                float nZ = Fbm2D(worldPos.xy * scale + offset * 2.11);

                return nX * blend.x + nY * blend.y + nZ * blend.z;
            }

            void ComputeWeatherMask(
                float3 worldPos,
                float3 normalWS,
                out float mask,
                out float rimMask,
                out float patchScale)
            {
                mask = 0.0;
                rimMask = 0.0;
                patchScale = 1.0 / max(_PatchSize, 0.05);

                if (_WeatherAmount <= 0.0001)
                    return;

                float lenSq = dot(_WeatherDirection, _WeatherDirection);
                float3 weatherDir = (lenSq > 0.0001) ? (_WeatherDirection * rsqrt(lenSq)) : float3(0.0, 1.0, 0.0);

                float dirDot = dot(normalWS, weatherDir);
                float dirMask = smoothstep(_WeatherSlopeThreshold - 0.2, _WeatherSlopeThreshold + 0.2, dirDot);

                float warpX = TriplanarFbm(worldPos, normalWS, patchScale * 0.55, 5.2) - 0.5;
                float warpY = TriplanarFbm(worldPos, normalWS, patchScale * 0.55, 19.7) - 0.5;
                float warpZ = TriplanarFbm(worldPos, normalWS, patchScale * 0.55, 37.1) - 0.5;
                float3 warpedPos = worldPos + float3(warpX, warpY, warpZ) * (_WarpStrength * _PatchSize * 0.45);

                float macroNoise = TriplanarFbm(warpedPos, normalWS, patchScale, 0.0);
                float microNoise = TriplanarFbm(warpedPos, normalWS, patchScale * 3.8, 73.4) - 0.5;
                float field = saturate(macroNoise + microNoise * _EdgeNoise);

                float threshold = lerp(1.08, -0.08, _WeatherAmount);
                float patchMask = smoothstep(threshold - _EdgeSoftness, threshold + _EdgeSoftness, field);

                float outerBand = smoothstep(threshold - _EdgeSoftness * 3.0, threshold - _EdgeSoftness * 0.2, field);
                rimMask = saturate((outerBand - patchMask) * dirMask);

                float fullCoat = saturate((_WeatherAmount - 0.985) / 0.015);
                mask = lerp(saturate(patchMask * dirMask), 1.0, fullCoat);
            }

            float3 BoxProjectedReflectDir(float3 reflDirWS, float3 worldPos)
            {
                float3 rbMax = (_ProbeBoxMax - worldPos) / reflDirWS;
                float3 rbMin = (_ProbeBoxMin - worldPos) / reflDirWS;

                float3 rbminmax;
                rbminmax.x = (reflDirWS.x > 0.0) ? rbMax.x : rbMin.x;
                rbminmax.y = (reflDirWS.y > 0.0) ? rbMax.y : rbMin.y;
                rbminmax.z = (reflDirWS.z > 0.0) ? rbMax.z : rbMin.z;

                float fa = min(min(rbminmax.x, rbminmax.y), rbminmax.z);
                float3 hitPosWS = worldPos + reflDirWS * fa;
                return normalize(hitPosWS - _ProbePos);
            }

            float3 SamplePuddleReflection(float3 worldPos, float3 normalWS, float3 viewDirWS, float smoothness)
            {
                float3 reflDir = reflect(-viewDirWS, normalWS);
                if (_UseBoxProjection > 0.5)
                {
                    reflDir = BoxProjectedReflectDir(reflDir, worldPos);
                }

                float perceptualRoughness = PerceptualSmoothnessToPerceptualRoughness(smoothness);
                return GlossyEnvironmentReflection(reflDir, worldPos, perceptualRoughness, 1.0);
            }

            v2f vert(Attributes input)
            {
                v2f output = (v2f)0;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_TRANSFER_INSTANCE_ID(input, output);

                VertexPositionInputs vertexInput = GetVertexPositionInputs(input.positionOS.xyz);
                VertexNormalInputs normalInput = GetVertexNormalInputs(input.normalOS, input.tangentOS);

                output.positionCS = vertexInput.positionCS;
                output.positionWS = vertexInput.positionWS;
                output.uv = input.uv;
                output.normalWS = normalInput.normalWS;
                output.fogCoord = ComputeFogFactor(output.positionCS.z);
                return output;
            }

            float4 frag(v2f v) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(v);

                float3 N = normalize(v.normalWS);
                float3 V = normalize(GetCameraPositionWS() - v.positionWS);
                float3 L = normalize(_MainLightPosition.xyz);
                float3 H = normalize(V + L);

                float NH = saturate(dot(N, H));
                float NL = dot(N, L) * 0.5 + 0.5;

                float3 baseMap = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, v.uv).rgb;

                float specularNH = smoothstep(
                    (1.0 - _SpecularStep * 0.05) - _SpecularStepSmooth * 0.05,
                    (1.0 - _SpecularStep * 0.05) + _SpecularStepSmooth * 0.05,
                    NH
                );
                float shadowNL = smoothstep(_ShadowStep - _ShadowStepSmooth, _ShadowStep + _ShadowStepSmooth, NL);

                v.shadowCoord = TransformWorldToShadowCoord(v.positionWS);
                float shadow = MainLightRealtimeShadow(v.shadowCoord);
                float lightFactor = saturate(shadow * shadowNL);

                float3 diffuse = _MainLightColor.rgb * baseMap * _BaseColor.rgb * lightFactor;
                float3 specular = _SpecularColor.rgb * lightFactor * specularNH;
                float3 finalColor = diffuse + specular;

                #if defined(_WEATHERMODE_SNOW)
                    float mask, rimMask, patchScale;
                    ComputeWeatherMask(v.positionWS, N, mask, rimMask, patchScale);

                    finalColor *= lerp(1.0, 1.0 - _SnowRimDarkness, rimMask * _WeatherOpacity);

                    float shadeVar = lerp(0.92, 1.02, TriplanarFbm(v.positionWS, N, patchScale * 2.2, 112.0));
                    float3 snowColor = lerp(_SnowShadowColour.rgb, _SnowColour.rgb, lightFactor) * shadeVar;

                    float glintHash = Hash21(floor(v.positionWS.xz * 24.0 + V.xz * 1.5));
                    float glint = step(0.994, glintHash) * specularNH * lightFactor;
                    snowColor += _SnowColour.rgb * glint * _SnowGlintStrength;

                    finalColor = lerp(finalColor, snowColor, saturate(mask * _WeatherOpacity));

                #elif defined(_WEATHERMODE_RAIN)
                    float mask, rimMask, patchScale;
                    ComputeWeatherMask(v.positionWS, N, mask, rimMask, patchScale);

                    float wetSpotMask = saturate((mask + rimMask * 0.75) * _WeatherOpacity);
                    float puddleCore = saturate(mask * _WeatherOpacity);

                    // Slight normal perturbation near puddle edges so reflections stay organic
                    float edgePerturb = (Fbm2D(v.positionWS.xz * (patchScale * 6.0)) - 0.5) * _PuddleDistortion * (1.0 - mask);
                    float3 puddleN = normalize(N + float3(edgePerturb, 0.0, edgePerturb));

                    float3 envRefl = SamplePuddleReflection(v.positionWS, puddleN, V, _PuddleSmoothness);
                    float fresnel = saturate(pow(1.0 - saturate(dot(puddleN, V)), 3.0) * _PuddleFresnelStrength);

                    float3 wetDiffuse = diffuse * lerp(1.0, 1.0 - _PuddleDarken, wetSpotMask) * lerp(1.0, _PuddleTint.rgb, puddleCore);
                    float3 wetSpecular = _SpecularColor.rgb * _MainLightColor.rgb *
                        (specularNH * lerp(1.0, _PuddleReflectBoost, puddleCore)) * lightFactor;

                    float reflWeight = saturate((puddleCore * 0.75 + fresnel * 0.5) * _PuddleReflectionStrength);
                    float3 puddleColor = lerp(wetDiffuse + wetSpecular, envRefl * _PuddleTint.rgb + wetSpecular * 0.5, reflWeight);

                    finalColor = lerp(finalColor, puddleColor, wetSpotMask);
                #endif

                finalColor = MixFog(finalColor, v.fogCoord);
                return float4(finalColor, 1.0);
            }
            ENDHLSL
        }

        UsePass "Universal Render Pipeline/Lit/ShadowCaster"
    }
}