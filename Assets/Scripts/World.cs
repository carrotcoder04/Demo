using UnityEngine;

public class World : MonoBehaviour
{
    [SerializeField] private Config config;
    private Camera[] cameras;

    private void Awake()
    {
        int n = this.config.InitPlayer;
        cameras = new Camera[n];
        for (int i = 0; i < n; i++)
        {
            var layer = LayerMask.NameToLayer("Row" + i);
            var world = new GameObject($"World {i}");
            world.layer = layer;
            var cam = new GameObject("Camera").AddComponent<Camera>();
            var tf = cam.transform;
            tf.SetParent(world.transform);
            tf.localPosition = new Vector3(0, 0, -10);
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Color.black;
            cam.cullingMask = 1 << layer;
            cam.rect = new Rect(0, (float)(n-i-1)/ n, 1, 1f / n);
            cameras[i] = cam;
        }
    }

    public Camera[] GetCameras()
    {
        return cameras;
    }
}
