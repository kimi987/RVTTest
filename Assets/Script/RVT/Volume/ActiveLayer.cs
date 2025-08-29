using System.Collections.Generic;
using UnityEngine;

namespace RVT
{
    public class ActiveLayer
    {
        private int _currentLod;
        private GameObject _layer;

        private Dictionary<int, GameObject> _tiles;   //RVT Tile
        private Dictionary<int, Texture2D> _textures; //RVT


        public ActiveLayer(GameObject layer, int lod, int maxTileNum)
        {
            _layer = layer;
            _currentLod = lod;
            _tiles = new Dictionary<int, GameObject>(maxTileNum >> lod);
            _textures = new Dictionary<int, Texture2D>(maxTileNum >> lod);
        }

        public void AddTile(int index, GameObject tile, float halfMapSize, float tileSize, float y)
        {
            //tile.transform.position = new Vector3(x, y, z);
            tile.transform.position = new Vector3(halfMapSize, y, halfMapSize);
            tile.transform.localScale = new Vector3(-1, 1, 1);
            tile.transform.parent = _layer.transform;
            tile.layer = _layer.layer;
            _tiles.Add(index, tile);
        }

        public bool CheckTileExist(int index)
        {
            return _tiles.ContainsKey(index);
        }
    }
}