Shader "Kimi/Test/TestBlendSplat"
{
    Properties
    {
        [Title(TestBlend)]
        [Main(Base, _, off, off)]
        _BaseGroup("Base Group", float) = 0
        [SubToggle(Base, _USE_UV1)] _USE_UV1("Use UV 1", float) = 0.0
        [Sub(Base)]_Layer1 ("Layer 1", 2D) = "black" {}
        [Sub(Base)]_Layer1Normal("Layer 1 Normal", 2D) = "bump" {}
        [Sub(Base)]_Layer1NormalScale("Layer 1 Normal Scale", float) = 1
        [Sub(Base)]_Layer2 ("Layer 2", 2D) = "black" {}
        [Sub(Base)]_Layer2Normal("Layer 2 Normal", 2D) = "bump" {}
        [Sub(Base)]_Layer2NormalScale("Layer 2 Normal Scale", float) = 1
        [Sub(Base)]_Layer3 ("Layer 2", 2D) = "black" {}
        [Sub(Base)]_Layer3Normal("Layer 2 Normal", 2D) = "bump" {}
        [Sub(Base)]_Layer3NormalScale("Layer 2 Normal Scale", float) = 1
        
        [Sub(Base)]_Splat ("Control (RGBA)", 2D) = "black" {}

        [SubToggle(Base, _RECEIVE_SHADOWS)] _ReceiveShadows("Receive Shadows", Float) = 1.0
        //LightMap
        //		_LightMapLight ("Light Map Light", 2D) = "black" {}
        //		_LightMapDir("Light Map Dir", 2D) = "black" {}
        //?? 是否需要reflect probe

    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Opaque" "RenderPipeline" = "UniversalRenderPipeline" "UniversalMaterialType" = "Lit" "IgnoreProjector" = "True"
        }

        Pass
        {
            Name "ForwardLit"
            Tags{"LightMode" = "UniversalForward"}
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS
            // #pragma multi_compile _ LIGHTMAP_SHADOW_MIXING
            // #pragma multi_compile _ SHADOWS_SHADOWMASK
            // #pragma multi_compile _ DIRLIGHTMAP_COMBINED
            #pragma multi_compile _ LIGHTMAP_ON
            #pragma multi_compile _ DYNAMICLIGHTMAP_ON
            #pragma multi_compile _ LOW_QUALITY MID_QUALITY
            #pragma shader_feature_local _RECEIVE_SHADOWS
            #pragma shader_feature_local _USE_UV1
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                float3 normal : NORMAL;
                float4 tangentOS : TANGENT;
                real4 color : COLOR;

                // #if defined(LIGHTMAP_ON)
                float2 staticLightmapUV   : TEXCOORD1;
                // #endif

                #ifdef DYNAMICLIGHTMAP_ON
                float2 dynamicLightmapUV  : TEXCOORD2;
                #endif
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 posW : TEXTCOORD1;
                float3 normalW : TEXTCOORD2;
                real4 color : TEXTCOORD3;
                float4 tangentW : TEXTCOORD4;
                float3 bitangentWS : TEXTCOORD5;

                #if defined(_MAIN_LIGHT_SHADOWS) && defined(_RECEIVE_SHADOWS)
                half4 shadowCoord : TEXTCOORD6;
                #endif
                // half3 vertexSH : TEXTCOORD6;
                float2 staticLightmapUV : TEXCOORD7;
                half3 vertexSH : TEXTCOORD8;
                #ifdef DYNAMICLIGHTMAP_ON
                float2  dynamicLightmapUV : TEXCOORD9; // Dynamic lightmap UVs
                #endif
            };

            CBUFFER_START(UnityPerMaterial)
                float4 _Layer1_ST;
                float4 _Layer2_ST;
                float4 _Layer3_ST;
                float4 _Splat_ST;
            
                half _Layer1NormalScale;
                half _Layer2NormalScale;
                half _Layer3NormalScale;
            CBUFFER_END

            TEXTURE2D(_Layer1);
            SAMPLER(sampler_Layer1);
            TEXTURE2D(_Layer1Normal);
            SAMPLER(sampler_Layer1Normal);

            TEXTURE2D(_Layer2);
            SAMPLER(sampler_Layer2);
            TEXTURE2D(_Layer2Normal);
            SAMPLER(sampler_Layer2Normal);

            TEXTURE2D(_Layer3);
            SAMPLER(sampler_Layer3);
            TEXTURE2D(_Layer3Normal);
            SAMPLER(sampler_Layer3Normal);
            
            TEXTURE2D(_Splat);
            SAMPLER(sampler_Splat);
            
            v2f vert(appdata v)
            {
                v2f o;

                #ifdef LOW_QUALITY
                o.uv = v.uv;
                o.vertex = TransformObjectToHClip(v.vertex.xyz);
                o.posW = TransformObjectToWorld(v.vertex.xyz);
                o.normalW = TransformObjectToWorldNormal(v.normal);
                o.color = v.color;
                #if defined(LIGHTMAP_ON)
                OUTPUT_LIGHTMAP_UV(v.staticLightmapUV, unity_LightmapST, o.staticLightmapUV);
                #else
                o.staticLightmapUV = v.staticLightmapUV;
                #endif

                #ifdef DYNAMICLIGHTMAP_ON
                o.dynamicLightmapUV = v.dynamicLightmapUV.xy * unity_DynamicLightmapST.xy + unity_DynamicLightmapST.zw;
                #endif
                OUTPUT_SH(o.normalW.xyz, o.vertexSH);
                #else
                o.uv = v.uv;
                o.vertex = TransformObjectToHClip(v.vertex.xyz);
                o.posW = TransformObjectToWorld(v.vertex.xyz);
                o.normalW = TransformObjectToWorldNormal(v.normal);
                o.color = v.color;
                real sign = real(v.tangentOS.w) * GetOddNegativeScale();
                o.tangentW = half4(real3(TransformObjectToWorldDir(v.tangentOS.xyz)), sign);;
                o.bitangentWS = real3(cross(o.normalW, float3(o.tangentW.xyz))) * sign;
                #if defined(LIGHTMAP_ON)
                OUTPUT_LIGHTMAP_UV(v.staticLightmapUV, unity_LightmapST, o.staticLightmapUV);
                #else
                o.staticLightmapUV = v.staticLightmapUV;
                #endif
                
                #ifdef DYNAMICLIGHTMAP_ON
                o.dynamicLightmapUV = v.dynamicLightmapUV.xy * unity_DynamicLightmapST.xy + unity_DynamicLightmapST.zw;
                #endif

                #if defined(_MAIN_LIGHT_SHADOWS) && defined(_RECEIVE_SHADOWS)
                o.shadowCoord = TransformWorldToShadowCoord(o.posW);
                #endif
                #endif
                return o;
            }

            half4 frag(v2f i) : SV_Target
            {
                 real4 col_control = SAMPLE_TEXTURE2D(_Splat, sampler_Splat, TRANSFORM_TEX(i.uv, _Splat)).rgba;
                float2 layer1UV = TRANSFORM_TEX(i.uv, _Layer1);
                real3 finalCol = SAMPLE_TEXTURE2D(_Layer1, sampler_Layer1, layer1UV).rgb * i.color.rgb * col_control.r;
                float2 layer2UV = TRANSFORM_TEX(i.uv, _Layer2);
                finalCol += col_control.g * SAMPLE_TEXTURE2D(_Layer2, sampler_Layer2, layer2UV).rgb;
                float2 layer3UV = TRANSFORM_TEX(i.uv, _Layer3);
                finalCol += col_control.b * SAMPLE_TEXTURE2D(_Layer3, sampler_Layer3, layer3UV).rgb;
                return float4(finalCol, 1);
            }
            ENDHLSL
        }
//        UsePass "Hidden/Omnigames/DepthNormalsOnly/DepthNormalsOnly"
    }
    //CustomEditor "FYC.Editor.CustomShaderGUI"
}