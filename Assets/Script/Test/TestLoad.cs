using RVT;
using UnityEngine;

public class TestLoad : MonoBehaviour
{
    public Mesh mesh;

    public GameObject obj;
    // Start is called before the first frame update
    void Start()
    {
        obj = ResourceMgr.Instance.LoadResource<GameObject>("tile_003");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
