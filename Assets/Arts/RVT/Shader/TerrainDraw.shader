Shader "Kimi/Test/TerrainDraw"
{
    Properties
    {
//        [Sub(Base)]_Layer1 ("Layer 1", 2D) = "black" {}
//        [Sub(Base)]_Layer1Normal("Layer 1 Normal", 2D) = "bump" {}
//        [Sub(Base)]_Layer1NormalScale("Layer 1 Normal Scale", float) = 1
//        [Sub(Base)]_Layer2 ("Layer 2", 2D) = "black" {}
//        [Sub(Base)]_Layer2Normal("Layer 2 Normal", 2D) = "bump" {}
//        [Sub(Base)]_Layer2NormalScale("Layer 2 Normal Scale", float) = 1
//        [Sub(Base)]_Layer3 ("Layer 2", 2D) = "black" {}
//        [Sub(Base)]_Layer3Normal("Layer 2 Normal", 2D) = "bump" {}
//        [Sub(Base)]_Layer3NormalScale("Layer 2 Normal Scale", float) = 1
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

            // CBUFFER_START(UnityPerMaterial)
            //     float4 _Layer1_ST;
            //     float4 _Layer2_ST;
            //     float4 _Layer3_ST;
            //     float4 _Control_ST;
            //
            //     half _Layer1NormalScale;
            //     half _Layer2NormalScale;
            //     half _Layer3NormalScale;
            // CBUFFER_END

            TEXTURE2D_ARRAY(_AlbedoVTArray);
            SAMPLER(sampler_AlbedoVTArray);

            float2 _TileSize;

            int _BottomLeftIndexX;
            int _BottomLeftIndexZ;
            
            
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
                half2 uv = half2(i.posW.x, i.posW.z);

                int2 indexes = int2(i.posW.x / (int)_TileSize.x, i.posW.z / (int)_TileSize.y);

                int index = (indexes.x - _BottomLeftIndexX) + (indexes.y - _BottomLeftIndexZ) * 4;

                half2 texUVPos = (uv - indexes * _TileSize);

                half4 col;
                // if(texUVPos.x%_TileSize.x <= 0.0001) {
                //     half2 texUV = (uv - indexes * _TileSize) / _TileSize;
                //     col = SAMPLE_TEXTURE2D_ARRAY(_AlbedoVTArray, sampler_AlbedoVTArray, texUV , index);
                //     col += SAMPLE_TEXTURE2D_ARRAY(_AlbedoVTArray, sampler_AlbedoVTArray, float2(1,1) , index - 1);
                //     col.rgb *= 0.5;
                // }else
                {
                    half2 texUV = (uv - indexes * _TileSize) / _TileSize;
                    col = SAMPLE_TEXTURE2D_ARRAY(_AlbedoVTArray, sampler_AlbedoVTArray, texUV , index);
                }
                return col;
            }
            ENDHLSL
        }
//        UsePass "Hidden/Omnigames/DepthNormalsOnly/DepthNormalsOnly"
    }
    //CustomEditor "FYC.Editor.CustomShaderGUI"
}