Shader "Kimi/Test/TestBlend"
{
    Properties
    {
        [Title(TestBlend)]
        [Main(Base, _, off, off)]
        _BaseGroup("Base Group", float) = 0
        [SubToggle(Base, _USE_UV1)] _USE_UV1("Use UV 1", float) = 0.0
//        [Sub(Base)]_Layer1 ("Layer 1", 2D) = "black" {}
//        [Sub(Base)]_Layer1Normal("Layer 1 Normal", 2D) = "bump" {}
//        [Sub(Base)]_Layer1NormalScale("Layer 1 Normal Scale", float) = 1
//        [Sub(Base)]_Layer2 ("Layer 2", 2D) = "black" {}
//        [Sub(Base)]_Layer2Normal("Layer 2 Normal", 2D) = "bump" {}
//        [Sub(Base)]_Layer2NormalScale("Layer 2 Normal Scale", float) = 1
//        [Sub(Base)]_Layer3 ("Layer 2", 2D) = "black" {}
//        [Sub(Base)]_Layer3Normal("Layer 2 Normal", 2D) = "bump" {}
//        [Sub(Base)]_Layer3NormalScale("Layer 2 Normal Scale", float) = 1
        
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
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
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

            TEXTURE2D_ARRAY(_AlbedoArray);
            SAMPLER(sampler_AlbedoArray);

            TEXTURE2D_ARRAY(_NormalArray);
            SAMPLER(sampler_NormalArray);

            float2 _TileSize;
            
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
                half2 uv = half2(i.posW.x, i.posW.z);
                
                half4 col_grass = SAMPLE_TEXTURE2D_ARRAY(_AlbedoArray, sampler_AlbedoArray, (i.uv.xy)%1, 0);
                half4 col_soil = SAMPLE_TEXTURE2D_ARRAY(_AlbedoArray, sampler_AlbedoArray, (i.uv.xy)%1, 1);
                half4 col_rock = SAMPLE_TEXTURE2D_ARRAY(_AlbedoArray, sampler_AlbedoArray, (i.uv.xy)%1, 2);

                half3 normal_grass = UnpackNormal(SAMPLE_TEXTURE2D_ARRAY(_NormalArray, sampler_NormalArray, (i.uv.xy)%1, 0));
                half3 normal_soil = UnpackNormal(SAMPLE_TEXTURE2D_ARRAY(_NormalArray, sampler_NormalArray, (i.uv.xy)%1, 1));
                half3 normal_rock = UnpackNormal(SAMPLE_TEXTURE2D_ARRAY(_NormalArray, sampler_NormalArray, (i.uv.xy)%1, 2));

                
                real sgn = i.tangentW.w;
                real3 bitangent = sgn * cross(i.normalW.xyz, i.tangentW.xyz);
                real3x3 tangentToWorld = real3x3(i.tangentW.xyz, bitangent.xyz, i.normalW.xyz);

                half3 normalW_grass = normalize(TransformTangentToWorld(normal_grass, tangentToWorld)); 
                half3 normalW_soil = normalize(TransformTangentToWorld(normal_soil, tangentToWorld)); 
                half3 normalW_rock = normalize(TransformTangentToWorld(normal_rock, tangentToWorld)); 
               
                half2 splatUV = (uv % _TileSize) / _TileSize;

                //half4 splatCol = SAMPLE_TEXTURE2D(_Splat, sampler_Splat, i.uv.yx);
                half4 splatCol = SAMPLE_TEXTURE2D(_Splat, sampler_Splat, i.uv.xy);
                //half4 splatCol = SAMPLE_TEXTURE2D(_Splat, sampler_Splat, splatUV);
                float3 finalNormalTS = normalize(normal_grass * splatCol.r + normal_soil * splatCol.g + normal_rock + splatCol.b);
                half3 normalW = normalize(TransformTangentToWorld(finalNormalTS, tangentToWorld)); 
                ///half3 normalW = normalize(normalW_grass * splatCol.r + normalW_soil * splatCol.g + normalW_rock + splatCol.b);
                half3 albedo = col_grass.rgb * splatCol.r + col_soil.rgb * splatCol.g + col_rock * splatCol.b;

                Light light = GetMainLight();

                half3 radiance = light.color * saturate(dot(normalW, normalize(light.direction)));

                return float4(albedo * radiance, 1);
            }
            ENDHLSL
        }
//        UsePass "Hidden/Omnigames/DepthNormalsOnly/DepthNormalsOnly"
    }
    //CustomEditor "FYC.Editor.CustomShaderGUI"
}