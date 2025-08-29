
using UnityEngine;

namespace RVT
{
    public class MaterialManager : MonoBehaviour
    {
        public static MaterialManager Instance;
        public Shader BlendShader;
        public Shader DrawVTShader;

        private void OnEnable()
        {
            Instance = this;
        }

        public Material GetBlendMaterial()
        {
            return new Material(BlendShader);
        }

        public Material GetDrawVTMaterial()
        {
            return new  Material(DrawVTShader);
        }
    }
}