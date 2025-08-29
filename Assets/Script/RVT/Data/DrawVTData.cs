using System.Collections.Generic;
using UnityEngine;

namespace RVT.Data
{
    public class DrawVTData
    {
        public static List<DrawVTData> DrawVTDataList = new List<DrawVTData>();

        public int IndexX;
        public int IndexZ;
        public int Lod;
        public float BlockSize;
        public Vector3 BlockPosition;
        public Texture2D SplatTexture;


        public static void AddNewDrawVTData(int indexX, int indexZ, int lod, float size, Vector3 pos, Texture2D splat)
        {
            var drawVTData = new DrawVTData();
            drawVTData.IndexX = indexX;
            drawVTData.IndexZ = indexZ;
            drawVTData.Lod = lod;
            drawVTData.SplatTexture = splat;
            drawVTData.BlockSize = size;
            drawVTData.BlockPosition = pos;
            DrawVTDataList.Add(drawVTData);
        }
    }
}