using System.Collections.Generic;
using RVT.Data;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace RVT
{
    public class DrawVTRenderFeature : ScriptableRendererFeature
    {
        public string profileId;
        public RenderPassEvent renderPassEvent = RenderPassEvent.BeforeRenderingOpaques;
        public Material drawMaterial;
        public Material compressMaterial;  //压缩贴图
        public int texSize = 512;
        public RenderTexture debugTexture;
        
        class DrawVTRenderPass : ScriptableRenderPass
        {
            private ProfilingSampler _profilingSampler;
            private List<DrawVTData> _drawVTDataList;
            private int _texSize;

            private Material _drawMaterial;
            
            private bool _enableCompress;
            private ECompressType _compressType;
            private Material _compressMaterial;
            
            private RenderTargetHandle _rtHandle;

            private RenderTargetHandle _compressMediaRTHandle;
            private Texture _compressTarget;

            private RenderTexture _debugTexture;

            public DrawVTRenderPass(string profileId, RenderPassEvent passEvent, List<DrawVTData> drawVTDataList)
            {
                _profilingSampler = new ProfilingSampler(profileId);
                _drawVTDataList = drawVTDataList;
                renderPassEvent = passEvent;
                
                _rtHandle.Init("DrawVTTemp");
            }

            public void SetMaterial(Material mat)
            {
                _drawMaterial = mat;
            }

            public void SetTexSize(int texSize)
            {
                _texSize = texSize;
            }

            public void SetCompressMaterial(bool enableCompress, ECompressType compressType, Material mat)
            {
                _enableCompress = enableCompress;
                _compressType = compressType;
                _compressMaterial = mat;
            }
            
            public override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor)
            {
                base.Configure(cmd, cameraTextureDescriptor);
                var desc = cameraTextureDescriptor;
                desc.width = _texSize;
                desc.height = _texSize;
                desc.depthBufferBits = 0;
                desc.colorFormat = RenderTextureFormat.ARGB32;
                cmd.GetTemporaryRT(_rtHandle.id, desc);
                if (!_debugTexture)
                    _debugTexture = RenderTexture.GetTemporary(desc);
                
            }

            public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
            {
                if (_drawVTDataList == null || _drawVTDataList.Count == 0 || !_drawMaterial)
                    return;
                
                var cmd = CommandBufferPool.Get();

                using (new ProfilingScope(cmd, _profilingSampler))
                {
                    cmd.SetViewport(new Rect(0, 0, _texSize, _texSize));

                    var data = _drawVTDataList[0];
                    // for (int i = 0; i < _drawVTDataList.Count; i++)
                    // {
                    //     var data = _drawVTDataList[i];
                        if (data == null)
                            return;
                        var halfSize = data.BlockSize / 2;
                        Matrix4x4 projection = Matrix4x4.Ortho(-halfSize, halfSize, -halfSize,
                            halfSize, 1f, 100f);
                        var pos = data.BlockPosition + new Vector3(halfSize, 0,  halfSize);
                        //var cameraPos = pos + new Vector3(0, 10, 0);
                        Matrix4x4 view = new Matrix4x4
                        (
                            new Vector4(1.0f, 0.0f, 0.0f, 0.0f),
                            new Vector4(0.0f, 0.0f, 1.0f, 0.0f),
                            new Vector4(0.0f, 1.0f, 0.0f, 0.0f),
                            new Vector4(-pos.x, -pos.z, -10.0f, 1.0f)
                        );
                        //Debug.LogError("View = " + view);
                        
                        cmd.SetViewProjectionMatrices(view, projection);
                        cmd.SetRenderTarget(_rtHandle.id);
                        //cmd.SetRenderTarget(_debugTexture);
                        _drawMaterial.SetTexture("_Splat", data.SplatTexture);
                        cmd.DrawMesh(RVTUtils.fullscreenMesh, Matrix4x4.TRS(pos, Quaternion.identity, new Vector3(halfSize, 1, halfSize)), _drawMaterial);
                        
                        cmd.SetViewMatrix(Matrix4x4.identity);
                        cmd.SetProjectionMatrix(Matrix4x4.identity);
                        context.ExecuteCommandBuffer(cmd);
                        cmd.Clear();
                        // Debug.LogError($"Enable Compress = {_enableCompress}");
                    
                        RVTManager.Instance.Compress(cmd, _rtHandle.id, data.IndexX, data.IndexZ);
                        
// #if !UNITY_EDITOR && (UNITY_ANDROID || UNITY_IOS)
//                          Debug.LogError("Android !!!!!!!!!");
//                         //压缩成ASTC
//                         if (_enableCompress && _compressMaterial != null)
//                         {
//                             CompressUtils.GetIntermediateTextureHandle(cmd, _texSize, _compressType, ref _compressMediaRTHandle, out var blockSize);
//                             CompressUtils.SetCompressMaterialParam(_compressMaterial, _compressType);
//                             //_compressTarget = CompressUtils.GetTargetTexture(_compressType, _texSize, 0, true);
//                           
//                             if (CompressUtils.DecompressAstc())
//                             {
//                                 // CompressUtils.GetDecompressTexture(_compressType, _texSize);
//                                 // CompressUtils.CompressTexture(cmd, _compressMaterial, _rtHandle.id, _rtHandle.id, 
//                                 //     _compressMediaRTHandle.id, _texSize / blockSize, blockSize, 0, 0, true);
//                                 // RVTManager.Instance.SetVT(cmd, _rtHandle.id, data.IndexX, data.IndexZ);
//                                 //Debug 
//                                 CompressUtils.GetDecompressTexture(_compressType, _texSize);
//                                 CompressUtils.CompressTexture(cmd, _compressMaterial, _debugTexture, _debugTexture, 
//                                     _compressMediaRTHandle.id, _texSize / blockSize, blockSize, 0, 0, true);
//                                 RVTManager.Instance.SetVT(cmd, _debugTexture, data.IndexX, data.IndexZ);
//                             }
//                             else
//                             {
//                                 // RenderTargetHandle targetHandle = default;
//                                 var targetTexture = CompressUtils.GetTargetTexture(_compressType, _texSize, 0, true);
//                                 // CompressUtils.GetTargetRenderHandle(cmd, _compressType, _texSize, 0, true, ref targetHandle);
//                                 CompressUtils.CompressTexture(cmd, _compressMaterial, _debugTexture, targetTexture, 
//                                     _compressMediaRTHandle.id, _texSize / blockSize, blockSize, 0, 0, true);
//                                 RVTManager.Instance.SetVT(cmd, targetTexture, data.IndexX, data.IndexZ);
//                             }
//                         }
//                         else
// #else
//                         {
//                             Debug.LogError($"SetVT {data.IndexX}, {data.IndexZ}");
//                             //直接复制给Array
//                             //RVTManager.Instance.SetVT(cmd, _rtHandle.id, data.IndexX, data.IndexZ);
//                             RVTManager.Instance.SetVT(cmd, _debugTexture, data.IndexX, data.IndexZ);
//                         }
// #endif
                    // }
                    //还原                    
                    cmd.SetViewProjectionMatrices(renderingData.cameraData.camera.worldToCameraMatrix, renderingData.cameraData.camera.projectionMatrix);
                    context.ExecuteCommandBuffer(cmd);
                    CommandBufferPool.Release(cmd);
                    _drawVTDataList.RemoveAt(0);
                }
            }

            public override void OnCameraCleanup(CommandBuffer cmd)
            {
                base.OnCameraCleanup(cmd);
                cmd.ReleaseTemporaryRT(_rtHandle.id);
                //RenderTexture.ReleaseTemporary(_debugTexture);
            }
            
            public RenderTexture DebugTexture => _debugTexture;
        }
        
        private DrawVTRenderPass _drawVTRenderPass;
        
        public override void Create()
        {
            if (_drawVTRenderPass == null)
                _drawVTRenderPass = new DrawVTRenderPass(profileId, renderPassEvent, DrawVTData.DrawVTDataList);
        }

        public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
        {
            if (_drawVTRenderPass == null || RVTManager.Instance == null)
                return;
            
            _drawVTRenderPass.SetMaterial(drawMaterial);
            _drawVTRenderPass.SetTexSize(texSize);
            _drawVTRenderPass.SetCompressMaterial(RVTManager.Instance.enableCompress, RVTManager.Instance.compressType, compressMaterial);
            renderer.EnqueuePass(_drawVTRenderPass);

            debugTexture = _drawVTRenderPass.DebugTexture;
        }
    }
}