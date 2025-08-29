using UnityEngine;

namespace RVT
{
    public static class ShaderIDs
    {
        public static int AlbedoArray = Shader.PropertyToID("_AlbedoArray");
        public static int NormalArray = Shader.PropertyToID("_NormalArray");
        public static int Splat = Shader.PropertyToID("_Splat");
        public static int TileSize = Shader.PropertyToID("_TileSize");
        
        
        //VT
        public static int AlbedoVTArray = Shader.PropertyToID("_AlbedoVTArray");
        
        public static int BottomLeftIndexX = Shader.PropertyToID("_BottomLeftIndexX");
        public static int BottomLeftIndexZ = Shader.PropertyToID("_BottomLeftIndexZ");
        
        public static int CompressSourceTexture = Shader.PropertyToID("_CompressSourceTexture");
        public static int CompressSourceTextureMipLevel = Shader.PropertyToID("_CompressSourceTextureMipLevel");
        public static int CompressResult = Shader.PropertyToID("_CompressResult");
        public static int DestRectId = Shader.PropertyToID("_DestRectId");
        public static int IntegerFromQuintsId = Shader.PropertyToID("_IntegerFromQuintsId");
        public static int ColorQuanTableId = Shader.PropertyToID("_ColorQuanTableId");

        public static string GPUCompressSRGB = "_GPU_COMPRESS_SRGB";
        public static string COMPRESS_ASTC4X4 = "_COMPRESS_ASTC4x4";
        public static string COMPRESS_ASTC5X5 = "_COMPRESS_ASTC5x5";
        public static string COMPRESS_ASTC6X6 = "_COMPRESS_ASTC6x6";
        
    }
}