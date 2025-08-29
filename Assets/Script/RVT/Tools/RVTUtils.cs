using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace RVT
{
    public static class RVTUtils
    {
        static Mesh s_FullscreenMesh = null;

        private static Mesh h_FullscreenMesh = null;

        /// <summary>
        /// Returns a mesh that you can use with <see cref="CommandBuffer.DrawMesh(Mesh, Matrix4x4, Material)"/> to render full-screen effects.
        /// </summary>
        public static Mesh fullscreenMesh
        {
            get
            {
                if (s_FullscreenMesh != null)
                    return s_FullscreenMesh;

                float topV = 1.0f;
                float bottomV = 0.0f;

                s_FullscreenMesh = new Mesh { name = "Fullscreen Quad" };
                s_FullscreenMesh.SetVertices(new List<Vector3>
                {
                    new Vector3(-1.0f, 0.0f, -1.0f),
                    new Vector3(-1.0f, 0.0f, 1.0f),
                    new Vector3(1.0f, 0.0f, -1.0f),
                    new Vector3(1.0f,  0.0f, 1.0f)
                });

                s_FullscreenMesh.SetUVs(0, new List<Vector2>
                {
                    new Vector2(0.0f, bottomV),
                    new Vector2(0.0f, topV),
                    new Vector2(1.0f, bottomV),
                    new Vector2(1.0f, topV)
                });
                
                s_FullscreenMesh.SetNormals(new List<Vector3>
                {
                    new Vector3(0.0f, 1.0f, 0.0f),
                    new Vector3(0.0f, 1.0f, 0.0f),
                    new Vector3(0.0f, 1.0f, 0.0f),
                    new Vector3(0.0f, 1.0f, 0.0f)
                });
                
                s_FullscreenMesh.SetTangents(new List<Vector4>
                {
                    new Vector4(1.0f, 0.0f, 0.0f, 0.0f),
                    new Vector4(1.0f, 0.0f, 0.0f, 0.0f),
                    new Vector4(1.0f, 0.0f, 0.0f, 0.0f),
                    new Vector4(1.0f, 0.0f, 0.0f, 0.0f)
                });

                s_FullscreenMesh.SetIndices(new[] { 0, 1, 2, 2, 1, 3 }, MeshTopology.Triangles, 0, false);
                s_FullscreenMesh.UploadMeshData(true);
                return s_FullscreenMesh;
            }
        }
        
        /// <summary>
        /// Returns a mesh that you can use with <see cref="CommandBuffer.DrawMesh(Mesh, Matrix4x4, Material)"/> to render full-screen effects.
        /// </summary>
        public static Mesh fullscreenMeshH
        {
            get
            {
                if (h_FullscreenMesh != null)
                    return h_FullscreenMesh;

                float topV = 1.0f;
                float bottomV = 0.0f;

                h_FullscreenMesh = new Mesh { name = "Fullscreen Quad" };
                h_FullscreenMesh.SetVertices(new List<Vector3>
                {
                    new Vector3(-1.0f, -1.0f, 0.0f),
                    new Vector3(-1.0f, 1.0f, 0.0f),
                    new Vector3(1.0f, -1.0f, 0.0f),
                    new Vector3(1.0f,  1.0f, 0.0f)
                });

                h_FullscreenMesh.SetUVs(0, new List<Vector2>
                {
                    new Vector2(0.0f, bottomV),
                    new Vector2(0.0f, topV),
                    new Vector2(1.0f, bottomV),
                    new Vector2(1.0f, topV)
                });

                h_FullscreenMesh.SetIndices(new[] { 0, 1, 2, 2, 1, 3 }, MeshTopology.Triangles, 0, false);
                h_FullscreenMesh.UploadMeshData(true);
                return h_FullscreenMesh;
            }
        }
    }
}