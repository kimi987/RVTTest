using System;
using System.Collections.Generic;
using RVT.Data;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;

namespace RVT
{
    public class RVTManager : MonoBehaviour
    {
        public static RVTManager Instance;
        public int currentLod;
        
        public float planeHeight;

        public float mapSizeX;    //地图大小
        public float mapSizeZ;    //地图大小
        public float tileSizeX;   //最小的块
        public float tileSizeZ;   //最小的块
        public int maxLod;
        public Camera followCamera;

        public int vtSize = 512;
        public List<Texture2D>  albedoTextures;
        public List<Texture2D> normalTextures;
        
        public bool enableCompress;
        public ECompressType compressType = ECompressType.ASTC_6X6;

        private TileVolume _tileVolume;
        private Dictionary<int, ActiveLayer> _activeLayers;
        private int _currentActiveLayer;
        private int _maxTileX;
        private int _maxTileZ;
        private int _maxTileNum;

        private int _bottomLeftIndexX = 0;
        private int _bottomLeftIndexZ = 0;
        
        private TextureLayerVolume _textureLayerVolume;
        private SplatVolume _splatVolume;
        private VTVolume _vtVolume;
        
        //Test Compress
        public Shader compressShader;
        private CompressUtils2  _compressUtils;
        private Texture _compressTarget;

        private void InitCompressUtils()
        {
            _compressUtils = GetComponent<CompressUtils2>();
            _compressUtils.ReInit(compressShader, vtSize, vtSize, compressType);
            _compressTarget = _compressUtils.CreateOutputTexture(1, 1, false, GraphicsFormat.R8G8B8A8_SRGB);
        }

        public void Compress(CommandBuffer cmd, RenderTargetIdentifier source, int indexX, int indexZ)
        {
            //CommandBuffer cmd = CommandBufferPool.Get("GPU Texture Compress");
            _compressUtils.CompressTexture(cmd, source, _compressTarget, 0,0, false);
            //Graphics.ExecuteCommandBuffer(cmd);
            SetVT(cmd, _compressTarget, indexX, indexZ);
            //CommandBufferPool.Release(cmd);
        }
        public int MaxTileZ
        {
            get { return _maxTileZ >> currentLod; }
        }
        
        public int MaxTileX
        {
            get { return _maxTileX >> currentLod; }
        }

        public int MaxTileNum
        {
            get { return _maxTileNum >> currentLod; }
        }

        private void OnEnable()
        {
            Instance = this;
            InitMaxTileNum();
            InitTileVolumes();
            InitLodLayer();
            InitTextureLayerVolume();
            InitSplatVolume();
            InitVTVolume();
            //Test
            InitCompressUtils();
        }

        private void InitMaxTileNum()
        {
            _maxTileX = (int)Math.Floor(mapSizeX / tileSizeX + 0.5f);
            _maxTileZ = (int)Math.Floor(mapSizeZ / tileSizeZ + 0.5f);
            _maxTileNum = _maxTileX * _maxTileZ;
            Debug.Log("MaxTileNum = " + _maxTileNum);
        }
        
        public int GetMaxTileNum()
        {
            return _maxTileNum;
        }

        public void GetIndex(float x, float z, out int indexX, out int indexZ)
        {
            indexX = (int)math.floor(x / (tileSizeX * math.pow(2, currentLod)) + 0.5f);
            indexZ = (int)math.floor(z / (tileSizeZ * math.pow(2, currentLod)) + 0.5f);
        }

        private int GetIndexX(float x, bool isFloor = true)
        {
            if (isFloor)
                return (int)math.floor(x / (tileSizeX * math.pow(2, currentLod)));
            
            return (int)math.ceil(x / (tileSizeX * math.pow(2, currentLod)));
        }

        private int GetIndexZ(float z, bool isFloor = true)
        {
            if (isFloor)
                return (int)math.floor(z / (tileSizeZ * math.pow(2, currentLod)));
            
            return (int)math.ceil(z / (tileSizeZ * math.pow(2, currentLod)));
        }

        /// <summary>
        /// 激活当前层
        /// </summary>
        /// <param name="lod"></param>
        /// <param name="index"></param>
        public void ActiveLayer(int lod, int index, int ix, int iz)
        {
            Debug.Log($"ActiveLayer {lod}, {index}");
            if (index < 0 || index >= _maxTileNum >> lod)
                return;
            if (_activeLayers.TryGetValue(lod, out var layer))
            {
                if (!layer.CheckTileExist(index))
                {
                    //Get Tile
                    var tileLayer = _tileVolume.GetLayer(lod);
                    var tile = tileLayer.GetTile(index);
                    //TODO
                    var splatData = _splatVolume.GetSplatTexture(lod, index, MaxTileX);
                    tileLayer.InitMaterial(splatData, tile, tileSizeX * math.pow(2, lod), tileSizeZ * math.pow(2, lod));
                    GetPosFromIndex(index, out var x, out var z);
                    layer.AddTile(index, tile, mapSizeX * 0.5f, tileSizeX, planeHeight);
                }

                {
                    var splatData = _splatVolume.GetSplatTexture(lod, index, MaxTileX);
                    //测试
                    DrawVTData.AddNewDrawVTData(ix, iz, currentLod, tileSizeX, Vector3.zero, 
                        splatData.Splat);
                }
             
            }
        }

        private void GetPosFromIndex(int index, out float x, out float z)
        {
            x = (float)index / (tileSizeX * Mathf.Pow(2, currentLod));
            z = (float)index / (tileSizeZ * Mathf.Pow(2, currentLod));
        }
        
        #region Texture Layer

        private void InitTextureLayerVolume()
        {
            if (_textureLayerVolume == null)
                _textureLayerVolume = new TextureLayerVolume(albedoTextures, normalTextures);
        }

        private void InitSplatVolume()
        {
            if (_splatVolume == null)
                _splatVolume = new SplatVolume();
        }
        
        #endregion

        #region Lod Layer

        private void InitTileVolumes()
        {
            if (_tileVolume == null)
                _tileVolume = new TileVolume(maxLod, _maxTileNum);
            
        }

        private void Update()
        {
            CheckAndActiveLayer();
        }

        private void InitLodLayer()
        {
            if (_activeLayers == null)
                _activeLayers = new Dictionary<int, ActiveLayer>(maxLod);
            for (int i = 0; i < maxLod; i++)
            {
                var layerName = "LodLayer_" + i;
                if (!GameObject.Find(layerName))
                {
                    var go = new GameObject(layerName);
                    go.layer = LayerMask.NameToLayer(layerName);
                    _activeLayers.Add(i, new ActiveLayer(go, i, _maxTileNum));
                }
            }
        }
        #endregion

        #region Camera

        public bool CheckCameraMove()
        {
            return false;
        }

        public bool debugActiveLayer = false;
        private void CheckAndActiveLayer()
        {
            if (followCamera == null)
                return;
            if (_currentActiveLayer != currentLod)
            {
                followCamera.cullingMask &= ~LayerMask.GetMask("LodLayer_" + _currentActiveLayer);
                followCamera.cullingMask |= LayerMask.GetMask("LodLayer_" + currentLod);
                _currentActiveLayer = currentLod;
            }
            var h = Mathf.Tan(followCamera.fieldOfView * 0.5f * Mathf.Deg2Rad);
            var w = h * followCamera.aspect;
            
            Vector3 dirLL_cam = new Vector3(-w, -h, 1f).normalized;
            Vector3 dirLR_cam = new Vector3( w, -h, 1f).normalized;
            Vector3 dirUR_cam = new Vector3( w,  h, 1f).normalized;
            Vector3 dirUL_cam = new Vector3(-w,  h, 1f).normalized;
            
            Vector3 dirLL_world = followCamera.transform.TransformDirection(dirLL_cam);
            Vector3 dirLR_world = followCamera.transform.TransformDirection(dirLR_cam);
            Vector3 dirUR_world = followCamera.transform.TransformDirection(dirUR_cam);
            Vector3 dirUL_world = followCamera.transform.TransformDirection(dirUL_cam);

            var cameraPos = followCamera.transform.position;
            var distance = planeHeight - cameraPos.y;
            if (followCamera.transform.forward.y * distance > 0 )
            {
                //有效
                distance = Mathf.Abs(distance);
                _hitLL = dirLL_world * distance + cameraPos;
                _hitLR = dirLR_world * distance + cameraPos;
                _hitUR = dirUR_world * distance + cameraPos;
                _hitUL = dirUL_world * distance + cameraPos;
                var maxX = Mathf.Max(_hitLL.x, _hitLR.x, _hitUR.x, _hitUL.x);
                var minX = Mathf.Min(_hitLL.x, _hitLR.x, _hitUR.x, _hitUL.x);
                var maxZ = Mathf.Max(_hitLL.z, _hitLR.z, _hitUR.z, _hitUL.z);
                var minZ = Mathf.Min(_hitLL.z, _hitLR.z, _hitUR.z, _hitUL.z);
                // var boundWidth = maxX - minX;
                // var boundHeight = maxZ - minZ;
                
                //Debug.Log($"{_hitLL}, {_hitLR}, {_hitUR}, {_hitUL}");
                var maxIndexX =  GetIndexX(maxX, false);
                var maxIndexZ = GetIndexZ(maxZ, false);
                var minIndexX = GetIndexX(minX);
                var minIndexZ = GetIndexZ(minZ);

                if (minIndexX == _bottomLeftIndexX  && minIndexZ == _bottomLeftIndexZ)
                    return;
                _bottomLeftIndexX = minIndexX;
                _bottomLeftIndexZ = minIndexZ;
                
                Shader.SetGlobalInt(ShaderIDs.BottomLeftIndexX, _bottomLeftIndexX);
                Shader.SetGlobalInt(ShaderIDs.BottomLeftIndexZ, _bottomLeftIndexZ);
                
                //Debug.Log($"{maxIndexX}, {maxIndexZ}, {minIndexX}, {minIndexZ}");

                for (int i = minIndexX; i <= maxIndexX; i++)
                {
                    if ( i < 0 || i >= MaxTileX )
                        continue;
                    for (int j = minIndexZ; j <= maxIndexZ; j++)
                    {
                        if (j <  0 || j >= MaxTileZ)
                            continue;
                        var index = i + j * MaxTileX;
                        ActiveLayer(currentLod, (int)index, i, j);
                    }
                }
            }
        }

        private Vector3 _hitLL;
        private Vector3 _hitLR;
        private Vector3 _hitUR;
        private Vector3 _hitUL;
        private void OnDrawGizmos()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(_hitLL, 0.2f);
            Gizmos.DrawWireSphere(_hitLR, 0.2f);
            Gizmos.DrawWireSphere(_hitUR, 0.2f);
            Gizmos.DrawWireSphere(_hitUL, 0.2f);
        }

        #endregion

        #region  VT

        private void InitVTVolume()
        {
            _vtVolume = new VTVolume(vtSize, 16, enableCompress, compressType);
        }

        //16
        public int SetVT(CommandBuffer cmd, int src, int indexX, int indexZ)
        {
            if (indexX < _bottomLeftIndexX || indexZ < _bottomLeftIndexZ)
                return -1;
            if (indexX > _bottomLeftIndexX + 3 || indexZ > _bottomLeftIndexZ + 3)
                return -1;
            
            var index = (indexX - _bottomLeftIndexX) + (indexZ - _bottomLeftIndexZ) * 4;
            _vtVolume.WriteTexture(cmd, src, vtSize, index);

            return index;
        }

        public int SetVT(CommandBuffer cmd, Texture src, int indexX, int indexZ)
        {
            if (indexX < _bottomLeftIndexX || indexZ < _bottomLeftIndexZ)
                return -1;
            if (indexX > _bottomLeftIndexX + 3 || indexZ > _bottomLeftIndexZ + 3)
                return -1;
            
            var index = (indexX - _bottomLeftIndexX) + (indexZ - _bottomLeftIndexZ) * 4;
            _vtVolume.WriteTexture(cmd, src, vtSize, index);

            return index;
        }
        
        #endregion
    }
}