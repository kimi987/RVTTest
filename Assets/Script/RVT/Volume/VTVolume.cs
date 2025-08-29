using System;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;

namespace RVT
{
    public class VTVolume
    {
        private Texture2DArray _albedoVTArray;
        private int _leftDownIndex;
        
        public Texture2DArray AlbedoVTArray => _albedoVTArray;
        
        public VTVolume(int texSize, int arraySize, bool isCompress, ECompressType eCompressType)
        {
            var texFormat = TextureFormat.RGBA32;
           #if !UNITY_EDITOR && (UNITY_ANDROID || UNITY_IOS)
            if (isCompress)
            {
                switch (eCompressType)
                {
                    case ECompressType.ASTC_6X6:
                        texFormat = TextureFormat.ASTC_6x6;
                        break;
                    case ECompressType.ASTC_5X5:
                        texFormat = TextureFormat.ASTC_5x5;
                        break;
                    case ECompressType.ASTC_4X4:
                        texFormat = TextureFormat.ASTC_4x4;
                        break;
                    default:
                        throw new ArgumentOutOfRangeException(nameof(eCompressType), eCompressType, null);
                }
            }
           #endif
            var gfxFormat = GraphicsFormatUtility.GetGraphicsFormat(texFormat, true);
            if (isCompress && CompressUtils.DecompressAstc())
                gfxFormat = GraphicsFormat.R8G8B8A8_UNorm;
            
            _albedoVTArray = new Texture2DArray(texSize, texSize, arraySize, gfxFormat, TextureCreationFlags.None, 0);
            _albedoVTArray.wrapMode = TextureWrapMode.Repeat;
            _albedoVTArray.filterMode = FilterMode.Bilinear;
            
            Shader.SetGlobalTexture(ShaderIDs.AlbedoVTArray, _albedoVTArray);
        }

        public void WriteTexture(CommandBuffer cmd, int src, int texSize, int index)
        {
            cmd.BeginSample("CopyTexture");
            Debug.LogError("Copy Texture = " + index + "__ " + _albedoVTArray.width + "__" + _albedoVTArray.depth);
            cmd.CopyTexture(src, 0, 0 , 0, 0, texSize, texSize,_albedoVTArray, index, 0, 0, 0);
            cmd.EndSample("CopyTexture");
        } 
        
        public void WriteTexture(CommandBuffer cmd, Texture src, int texSize, int index)
        {
            cmd.BeginSample("CopyTexture Texture");
            // Debug.LogError("Copy Texture 111 = " + index + "__" + texSize + "___" +src.width);
            cmd.CopyTexture(src, 0, 0 , 0, 0, texSize, texSize,_albedoVTArray, index, 0, 0, 0);
            cmd.EndSample("CopyTexture Texture");
        } 
    }
}