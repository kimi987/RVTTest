using UnityEngine;

namespace RVT
{
    public class SplatVolume
    {
        public SplatData GetSplatTexture(int lod, int index, int maxTile)
        {
            var tex = ResourceMgr.Instance.LoadResource<Texture2D>(GetSplatName(lod, index, maxTile));

            return new SplatData(tex);
        }

        private string GetSplatName(int lod, int index, int maxTile)
        {
            return $"Splat{lod}.tile_{index + 1}";
        }
    }

    public class SplatData
    {
        public Texture2D Splat;
        public bool DrawDone;

        public SplatData(Texture2D texture)
        {
            Splat = texture;
            DrawDone = false;
        }
    }
}