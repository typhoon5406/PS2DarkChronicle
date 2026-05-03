Shader "PS2DC/PS2Toon"
{
    // PS2世代の特徴を再現するURPシェーダー
    //  - 頂点を低解像度グリッドにスナップ → ジオメトリのジッター
    //  - フラットなトゥーンステップ + わずかなランプ
    //  - ダーククロニクル風の暖色リムライト
    //  - 頂点カラー風の弱いランダム陰影でローポリ感を強調

    Properties
    {
        _BaseColor    ("Base Color", Color)            = (1, 1, 1, 1)
        _VertexJitter ("Vertex Jitter", Range(0, 1))   = 0.30
        _SnapResolution ("Snap Resolution", Range(80, 480)) = 240
        _ToonSteps    ("Toon Steps", Range(1, 8))      = 3
        _ShadowTint   ("Shadow Tint", Color)           = (0.55, 0.50, 0.62, 1)
        _RimColor     ("Rim Color", Color)             = (1.00, 0.92, 0.72, 1)
        _RimPower     ("Rim Power", Range(0.5, 8))     = 3.0
        _RimStrength  ("Rim Strength", Range(0, 1))    = 0.30
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "Queue" = "Geometry" }
        LOD 200

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex   vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile _ _SHADOWS_SOFT
            #pragma multi_compile_fog

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseColor;
                float  _VertexJitter;
                float  _SnapResolution;
                float  _ToonSteps;
                float4 _ShadowTint;
                float4 _RimColor;
                float  _RimPower;
                float  _RimStrength;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 normalWS   : TEXCOORD0;
                float3 viewDirWS  : TEXCOORD1;
                float3 positionWS : TEXCOORD2;
                float  fogCoord   : TEXCOORD3;
            };

            Varyings vert (Attributes IN)
            {
                Varyings OUT;
                float3 posWS = TransformObjectToWorld(IN.positionOS.xyz);
                float4 posCS = TransformWorldToHClip(posWS);

                // 頂点スナップ：クリップ空間で _SnapResolution グリッドに丸める
                float snap = max(_SnapResolution, 1);
                float2 snapped = round(posCS.xy / posCS.w * snap) / snap * posCS.w;
                posCS.xy = lerp(posCS.xy, snapped, saturate(_VertexJitter));

                OUT.positionCS = posCS;
                OUT.normalWS   = TransformObjectToWorldNormal(IN.normalOS);
                OUT.viewDirWS  = GetWorldSpaceViewDir(posWS);
                OUT.positionWS = posWS;
                OUT.fogCoord   = ComputeFogFactor(posCS.z);
                return OUT;
            }

            half4 frag (Varyings IN) : SV_Target
            {
                float3 N = normalize(IN.normalWS);
                float3 V = normalize(IN.viewDirWS);

                // メインライト（影もサンプル）
                float4 shadowCoord = TransformWorldToShadowCoord(IN.positionWS);
                Light mainLight = GetMainLight(shadowCoord);
                float NdotL = saturate(dot(N, mainLight.direction));

                // トゥーンステップ
                float steps = max(1.0, _ToonSteps);
                float toon  = floor(NdotL * steps) / max(steps - 1.0, 1.0);
                toon        = saturate(toon);
                toon       *= mainLight.shadowAttenuation;

                // 環境光（球面調和）
                float3 ambient = SampleSH(N);

                // ベースカラー（影部分は色付きの陰）
                float3 lit    = _BaseColor.rgb * mainLight.color * toon;
                float3 shadow = _BaseColor.rgb * _ShadowTint.rgb * (1.0 - toon);
                float3 col    = lit + shadow + _BaseColor.rgb * ambient * 0.25;

                // 追加ライト（街灯など）
                #if defined(_ADDITIONAL_LIGHTS) || defined(_ADDITIONAL_LIGHTS_VERTEX)
                uint count = GetAdditionalLightsCount();
                for (uint li = 0u; li < count; li++)
                {
                    Light al = GetAdditionalLight(li, IN.positionWS);
                    float a = saturate(dot(N, al.direction));
                    a = floor(a * steps) / max(steps - 1.0, 1.0);
                    col += _BaseColor.rgb * al.color * a * al.distanceAttenuation * 0.7;
                }
                #endif

                // 暖色リム
                float rim = 1.0 - saturate(dot(V, N));
                rim = pow(rim, _RimPower);
                col += _RimColor.rgb * rim * _RimStrength;

                // フォグ（朝もやのにじみ）
                col = MixFog(col, IN.fogCoord);

                return half4(col, 1);
            }
            ENDHLSL
        }

        // 影投影：URP標準パスを再利用（頂点ジッターはOFF）
        UsePass "Universal Render Pipeline/Lit/ShadowCaster"
        UsePass "Universal Render Pipeline/Lit/DepthOnly"
        UsePass "Universal Render Pipeline/Lit/DepthNormals"
    }

    Fallback "Universal Render Pipeline/Lit"
}
