Shader "Kimi/Test/CompressTest"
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
            ZTest Always
            ZWrite Off
            Cull Off
            
            Name "ForwardLit"
            Tags{"LightMode" = "UniversalForward"}
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 4.5

            #pragma multi_compile_local _COMPRESS_ASTC4x4 _COMPRESS_ASTC5x5 _COMPRESS_ASTC6x6
            #pragma shader_feature_local __ _DECOMPRESS_RGB     // 目前仅在编辑器中测试用，不需要打包，因此改为shader_feature
            #pragma multi_compile __ _GPU_COMPRESS_SRGB

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "ShaderLibs/GPUTextureCompress.hlsl"
            
            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;

            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            v2f vert(appdata v)
            {
                v2f o;
                o.uv = v.uv;
                o.vertex = TransformObjectToHClip(v.vertex.xyz);
                return o;
            }

            uint4 frag(v2f i) : SV_Target
            {
                return Compress(floor(i.vertex.xy) * PIXEL_COUNT_1D);;
            }
            ENDHLSL
        }
//        UsePass "Hidden/Omnigames/DepthNormalsOnly/DepthNormalsOnly"
    }
    //CustomEditor "FYC.Editor.CustomShaderGUI"
}