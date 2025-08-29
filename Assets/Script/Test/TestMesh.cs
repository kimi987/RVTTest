using RVT;
using UnityEngine;

public class TestMesh : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        var matrix = Matrix4x4.TRS(new Vector3(16, 0, 16), Quaternion.identity, new Vector3(16, 1, 16));
        var mesh = RVTUtils.fullscreenMesh;
        GetComponent<MeshFilter>().sharedMesh = mesh;
        transform.position = matrix.GetColumn(3); // 第4列是平移
        transform.rotation = matrix.rotation;
        transform.localScale = matrix.lossyScale;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    [ContextMenu("PaintView")]
    public void PaintView()
    {
        Debug.LogError(Camera.main.worldToCameraMatrix);
    }
    [ContextMenu("PaintProjection")]
    public void PaintProjection()
    {
        Debug.LogError(Camera.main.projectionMatrix);
    }
}
