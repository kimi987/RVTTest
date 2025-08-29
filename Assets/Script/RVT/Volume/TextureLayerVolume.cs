using System.Collections.Generic;
using UnityEngine;

namespace RVT
{
    public class TextureLayerVolume
    {
        private Texture2DArray _albedoArray;
        //TODO Normal
        private Texture2DArray _normalArray;


        public TextureLayerVolume(List<Texture2D> albedoTextures, List<Texture2D> normalTextures)
        {
            _albedoArray = new Texture2DArray(albedoTextures[0].width, albedoTextures[0].height, albedoTextures.Count,
                albedoTextures[0].format, false);
            _albedoArray.wrapMode = TextureWrapMode.Repeat;
            _albedoArray.filterMode = FilterMode.Bilinear;

            for (int i = 0; i < albedoTextures.Count; i++)
            {
                Graphics.CopyTexture(albedoTextures[i], 0, 0, _albedoArray, i, 0);
            }
            
            
            _normalArray = new Texture2DArray(normalTextures[0].width, normalTextures[0].height, normalTextures.Count,
                normalTextures[0].format, false);
            _normalArray.wrapMode = TextureWrapMode.Repeat;
            _normalArray.filterMode = FilterMode.Bilinear;
            
            for (int i = 0; i < normalTextures.Count; i++)
            {
                Graphics.CopyTexture(normalTextures[i], 0, 0, _normalArray, i, 0);
            }
            
            Shader.SetGlobalTexture(ShaderIDs.AlbedoArray, _albedoArray);
            Shader.SetGlobalTexture(ShaderIDs.NormalArray, _normalArray);
        }

    }
}