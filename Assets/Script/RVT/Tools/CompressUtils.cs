using System;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace RVT
{
    public enum ECompressType
    {
        ASTC_6X6,
        ASTC_5X5,
        ASTC_4X4,
    }

    public static class CompressUtils
    {
        private static RenderTexture m_DecompressTexture;
        
        public static bool DecompressAstc()
        {
#if UNITY_EDITOR
            return true;
#else
            return false;
#endif
        }

        
        public static int BlockSize(ECompressType eCompressType)
        {
            switch (eCompressType)
            {
                case ECompressType.ASTC_6X6:
                    return 6;
                case ECompressType.ASTC_5X5:
                    return 5;
                case ECompressType.ASTC_4X4:
                    return 4;
                default:
                    throw new ArgumentOutOfRangeException(nameof(eCompressType), eCompressType, null);
            }
        }

        public static RenderTexture GetDecompressTexture(ECompressType eCompressType, int texSize)
        {
            if (m_DecompressTexture)
                GameObject.DestroyImmediate(m_DecompressTexture);
                
            m_DecompressTexture = new RenderTexture(texSize, texSize, 0, GraphicsFormat.R8G8B8A8_UNorm, 1);
            m_DecompressTexture.hideFlags = HideFlags.HideAndDontSave;
            m_DecompressTexture.name = "GPU Compressor Decompress Texture";
            m_DecompressTexture.enableRandomWrite = true;
            m_DecompressTexture.Create();
            
            return m_DecompressTexture;
        }

        private static int CompressBlockSize;
        public static void GetIntermediateTextureHandle(CommandBuffer buffer, int texSize, ECompressType compressType,
            ref RenderTargetHandle intermediateTextureHandle, out int blockSize)
        {
            CompressBlockSize = texSize / BlockSize(compressType);
            intermediateTextureHandle.Init("IntermediateTexture");
            buffer.GetTemporaryRT(intermediateTextureHandle.id, CompressBlockSize, CompressBlockSize, 0, FilterMode.Point,
                GraphicsFormat.R32G32B32A32_UInt
                , 1, true);
            
            blockSize = CompressBlockSize;
        }

        public static void SetCompressMaterialParam(Material material, ECompressType compressType)
        {
            switch (compressType)
            {
                case ECompressType.ASTC_6X6:
                    material.EnableKeyword(ShaderIDs.COMPRESS_ASTC6X6);
                    material.DisableKeyword(ShaderIDs.COMPRESS_ASTC4X4);
                    material.DisableKeyword(ShaderIDs.COMPRESS_ASTC5X5);

                    var quintsLookup = new float[]
                    {
                        0, 1, 2, 3, 4, 8, 9, 10, 11, 12, 16, 17, 18, 19, 20, 24, 25, 26, 27, 28, 5, 13, 21, 29, 6,
                        32, 33, 34, 35, 36, 40, 41, 42, 43, 44, 48, 49, 50, 51, 52, 56, 57, 58, 59, 60, 37, 45, 53, 61,
                        14,
                        64, 65, 66, 67, 68, 72, 73, 74, 75, 76, 80, 81, 82, 83, 84, 88, 89, 90, 91, 92, 69, 77, 85, 93,
                        22,
                        96, 97, 98, 99, 100, 104, 105, 106, 107, 108, 112, 113, 114, 115, 116, 120, 121, 122, 123, 124,
                        101, 109, 117, 125, 30,
                        102, 103, 70, 71, 38, 110, 111, 78, 79, 46, 118, 119, 86, 87, 54, 126, 127, 94, 95, 62, 39, 47,
                        55, 63, 31
                    };
                    for (int i = 0; i < quintsLookup.Length; i++)
                        quintsLookup[i] += 0.5f;

                    var colorQuantTable = new float[]
                    {
                        0, 0, 16, 16, 16, 32, 32, 32, 48, 48, 48, 48, 64, 64, 64, 2,
                        2, 2, 18, 18, 18, 34, 34, 34, 50, 50, 50, 50, 66, 66, 66, 4,
                        4, 4, 20, 20, 20, 36, 36, 36, 36, 52, 52, 52, 68, 68, 68, 6,
                        6, 6, 22, 22, 22, 38, 38, 38, 38, 54, 54, 54, 70, 70, 70, 8,
                        8, 8, 24, 24, 24, 24, 40, 40, 40, 56, 56, 56, 72, 72, 72, 10,
                        10, 10, 26, 26, 26, 26, 42, 42, 42, 58, 58, 58, 74, 74, 74, 12,
                        12, 12, 12, 28, 28, 28, 44, 44, 44, 60, 60, 60, 76, 76, 76, 14,
                        14, 14, 14, 30, 30, 30, 46, 46, 46, 62, 62, 62, 78, 78, 78, 78,
                        79, 79, 79, 79, 63, 63, 63, 47, 47, 47, 31, 31, 31, 15, 15, 15,
                        15, 77, 77, 77, 61, 61, 61, 45, 45, 45, 29, 29, 29, 13, 13, 13,
                        13, 75, 75, 75, 59, 59, 59, 43, 43, 43, 27, 27, 27, 27, 11, 11,
                        11, 73, 73, 73, 57, 57, 57, 41, 41, 41, 25, 25, 25, 25, 9, 9,
                        9, 71, 71, 71, 55, 55, 55, 39, 39, 39, 39, 23, 23, 23, 7, 7,
                        7, 69, 69, 69, 53, 53, 53, 37, 37, 37, 37, 21, 21, 21, 5, 5,
                        5, 67, 67, 67, 51, 51, 51, 51, 35, 35, 35, 19, 19, 19, 3, 3,
                        3, 65, 65, 65, 49, 49, 49, 49, 33, 33, 33, 17, 17, 17, 1, 1,
                    };
                    for (int i = 0; i < colorQuantTable.Length; i++)
                        colorQuantTable[i] += 0.5f;
                    material.SetFloatArray(ShaderIDs.IntegerFromQuintsId, quintsLookup);
                    material.SetFloatArray(ShaderIDs.ColorQuanTableId, colorQuantTable);
                    break;
                case ECompressType.ASTC_5X5:
                    material.EnableKeyword(ShaderIDs.COMPRESS_ASTC5X5);
                    material.DisableKeyword(ShaderIDs.COMPRESS_ASTC4X4);
                    material.DisableKeyword(ShaderIDs.COMPRESS_ASTC6X6);
                    break;
                case ECompressType.ASTC_4X4:
                    material.EnableKeyword(ShaderIDs.COMPRESS_ASTC4X4);
                    material.DisableKeyword(ShaderIDs.COMPRESS_ASTC5X5);
                    material.DisableKeyword(ShaderIDs.COMPRESS_ASTC6X6);
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(compressType), compressType, null);
            }
            
            if (DecompressAstc())
                material.EnableKeyword("_DECOMPRESS_RGB");
            else
                material.DisableKeyword("_DECOMPRESS_RGB");
        }

        public static void GetTargetRenderHandle(CommandBuffer cmd, ECompressType compressType, int texWidth, int mip, bool srgb, 
            ref RenderTargetHandle rtHandle)
        {
            var format = compressType == ECompressType.ASTC_4X4 ? GraphicsFormat.RGBA_ASTC4X4_SRGB :
                compressType == ECompressType.ASTC_5X5 ? GraphicsFormat.RGBA_ASTC5X5_SRGB : GraphicsFormat.RGBA_ASTC6X6_SRGB;

            if (DecompressAstc())
                format = GraphicsFormat.R8G8B8A8_UNorm;
            
            rtHandle.Init("TargetTex");
            cmd.GetTemporaryRT(rtHandle.id, texWidth, texWidth, 0, FilterMode.Bilinear,
                format, 1, false);

        }

        /// <summary>
        /// ASTC 只有移动端可以支持
        /// </summary>
        /// <param name="eCompressType"></param>
        /// <param name="texWidth"></param>
        /// <param name="mip"></param>
        /// <param name="srgb"></param>
        /// <param name="noCompressFallback"></param>
        /// <returns></returns>
        public static Texture2D GetTargetTexture(ECompressType eCompressType, int texWidth, int mip, bool srgb,
            GraphicsFormat noCompressFallback = GraphicsFormat.R8G8B8A8_UNorm)
        {
            var format = eCompressType == ECompressType.ASTC_4X4 ? TextureFormat.ASTC_4x4 :
                eCompressType == ECompressType.ASTC_5X5 ? TextureFormat.ASTC_5x5 : TextureFormat.ASTC_6x6;
            var gfxFormat = GraphicsFormatUtility.GetGraphicsFormat(format, srgb);

            if (DecompressAstc())
                gfxFormat = noCompressFallback;

            var descTexture = new Texture2D(texWidth, texWidth, gfxFormat, mip,
                mip > 1 ? TextureCreationFlags.MipChain : TextureCreationFlags.None);
            descTexture.Apply(false, true);

            return descTexture;
        }

        public static Texture2DArray GetTargetTextureArray(ECompressType eCompressType, int texWidth, int mip,
            int depth,
            bool srgb, GraphicsFormat noCompressFallback = GraphicsFormat.R8G8B8A8_UNorm)
        {
            var format = eCompressType == ECompressType.ASTC_4X4 ? TextureFormat.ASTC_4x4 :
                eCompressType == ECompressType.ASTC_5X5 ? TextureFormat.ASTC_5x5 : TextureFormat.ASTC_6x6;
            var gfxFormat = GraphicsFormatUtility.GetGraphicsFormat(format, srgb);

            var descTexture = new Texture2DArray(texWidth, texWidth, depth, gfxFormat,
                mip > 1 ? TextureCreationFlags.MipChain : TextureCreationFlags.None);
            descTexture.Apply(false, true);

            return descTexture;
        }


        public static void CompressTexture(CommandBuffer cmd, Material compressMat, RenderTargetIdentifier source,
            RenderTargetIdentifier target, RenderTargetIdentifier mediaTarget, int texSize, int mediaSize,
            int dstElement, int mipLevel, bool srgb = false)
        {
            cmd.SetRenderTarget(mediaTarget);
            int rtWidth = mediaSize >> mipLevel;
            cmd.SetViewport(new Rect(0f,  0f, rtWidth, rtWidth));
            
            if (DecompressAstc())
                cmd.SetRandomWriteTarget(1, m_DecompressTexture);

            if (QualitySettings.activeColorSpace == ColorSpace.Linear && srgb)
                cmd.EnableShaderKeyword(ShaderIDs.GPUCompressSRGB);
            else
                cmd.DisableShaderKeyword(ShaderIDs.GPUCompressSRGB);
            int destWidth = texSize >> mipLevel;
            
            cmd.SetGlobalVector(ShaderIDs.DestRectId, new Vector4(destWidth, destWidth, 1.0f / destWidth, 1.0f / destWidth));
            cmd.SetGlobalTexture(ShaderIDs.CompressSourceTexture, source);
            cmd.SetGlobalInt(ShaderIDs.CompressSourceTextureMipLevel, mipLevel);
            
            cmd.BeginSample("ASTC CompressTexture Pass");
            cmd.DrawMesh(RVTUtils.fullscreenMeshH, Matrix4x4.identity, compressMat);
            cmd.EndSample("ASTC CompressTexture Pass");
            
            cmd.SetRenderTarget(BuiltinRenderTextureType.None);

            if (!DecompressAstc())
            {
                cmd.BeginSample("CopyTexture Pass");
                cmd.CopyTexture(mediaTarget, 0, 0, 0, 0, rtWidth, rtWidth, target, dstElement, mipLevel, 0,0 );
                cmd.EndSample("CopyTexture Pass");
            }
            else
            {
                var blockSize = CompressBlockSize;
                cmd.CopyTexture(
                    m_DecompressTexture, 0, 0, 0, 0, 
                    rtWidth * blockSize, rtWidth * blockSize,
                    target, dstElement,mipLevel,0,0);
            }
           
        }
    }
}