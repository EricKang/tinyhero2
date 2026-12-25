using UnityEngine;
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
public class CameraWidthAdaptiveAdvanced : MonoBehaviour
{
    public Camera cam;
    public float size = 5f;

    private void Start()
    {
        Update();
    }
    private void Update()
    {
        if (cam != null) {
            
            float finalSize = size*(((Screen.height * 1.0f) / (Screen.width)) / 1.777f);
            cam.orthographicSize = finalSize;
        }
        
    }



}