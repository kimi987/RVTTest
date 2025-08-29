using System.Collections.Generic;
using UnityEngine;

namespace RVT
{
    public class TileVolume
    {
        public Dictionary<int, TileLayer> Layers;

        public int MaxNum;

        public TileVolume(int lodNum, int maxNum)
        {
            Layers = new Dictionary<int, TileLayer>(lodNum);
            MaxNum = maxNum;
        }

        public TileLayer GetLayer(int lod)
        {
            if (Layers.TryGetValue(lod, out var layer))
                return layer;
            layer = new TileLayer(lod, MaxNum);
            Layers.Add(lod, layer);
            return layer;
        }

        public GameObject GetTile(int lod, int index)
        {
            return GetLayer(lod).GetTile(index);
        }
}

    public class TileLayer
    {
        public int CurrentLod;
        public Dictionary<int, GameObject> Tiles;
        
        public Dictionary<int, Texture2D> AlbedoTextures;

        public Dictionary<int, Texture2D> NormalTextures;
        
        public const string TileName = "tileID";

        
        private Material _material;
        public TileLayer(int lod, int maxNum)
        {
            Tiles = new Dictionary<int, GameObject>(maxNum >> lod);
            CurrentLod = lod;
            Debug.Log($"Create Tile Layer {lod}, current Layer Capacity: {maxNum >> lod}");
        }

        public GameObject GetTile(int index)
        {
            if (Tiles.TryGetValue(index, out var tile))
                return tile;

            var prefab = ResourceMgr.Instance.LoadResource<GameObject>(GetMeshName(index));
            tile = GameObject.Instantiate(prefab);
            var meshCollider = tile.AddComponent<MeshCollider>();
            meshCollider.sharedMesh = tile.GetComponent<MeshFilter>().sharedMesh;
            Tiles[index] = tile;
            return tile;
        }

        //测试用, 之后绘制RVT
        public void InitMaterial(SplatData splatData, GameObject tile, float tileWidth, float tileHeight)
        {
            var mat = MaterialManager.Instance.GetDrawVTMaterial();
            mat.name = $"mat_{tile.name}";
            //mat.SetTexture(ShaderIDs.Splat, splatData.Splat);
            mat.SetVector(ShaderIDs.TileSize, new Vector2(tileWidth, tileHeight));
            tile.GetComponent<Renderer>().sharedMaterial = mat;
        }

        private string GetMeshName(int index)
        {
            return $"{TileName}_{CurrentLod}_{index}";
        }
    }
}