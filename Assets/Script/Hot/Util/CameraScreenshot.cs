using UnityEngine;
using System.IO;

public class CameraScreenshot : MonoBehaviour
{
    [Tooltip("需要截图的目标摄像机")]
    public Camera targetCamera;
    [Tooltip("截图分辨率宽度")]
    public int screenshotWidth = 1920;
    [Tooltip("截图分辨率高度")]
    public int screenshotHeight = 1080;

    private readonly string saveFolder = "Assets/Screenshot";

    [ContextMenu("截取摄像机画面并保存")]
    public void CaptureCameraImage()
    {
        if (targetCamera == null)
        {
            Debug.LogError("请赋值目标摄像机！");
            return;
        }

        // 文件夹不存在则创建
        if (!Directory.Exists(saveFolder))
        {
            Directory.CreateDirectory(saveFolder);
        }

        // 创建RenderTexture接收相机渲染
        RenderTexture rt = new RenderTexture(screenshotWidth, screenshotHeight, 24);
        targetCamera.targetTexture = rt;
        targetCamera.Render();

        // 激活RT，读取像素
        RenderTexture.active = rt;
        Texture2D screenshotTex = new Texture2D(screenshotWidth, screenshotHeight, TextureFormat.RGB24, false);
        screenshotTex.ReadPixels(new Rect(0, 0, screenshotWidth, screenshotHeight), 0, 0);
        screenshotTex.Apply();

        // 清理
        targetCamera.targetTexture = null;
        RenderTexture.active = null;
        DestroyImmediate(rt);

        // 生成文件名（时间戳避免覆盖）
        string fileName = $"cameraShot_{System.DateTime.Now:yyyyMMdd_HHmmss}.png";
        string fullPath = Path.Combine(saveFolder, fileName);

        // 保存PNG
        byte[] pngData = screenshotTex.EncodeToPNG();
        File.WriteAllBytes(fullPath, pngData);

        Debug.Log($"截图保存成功：{fullPath}");

        // Unity编辑器自动刷新资源
#if UNITY_EDITOR
        UnityEditor.AssetDatabase.Refresh();
#endif
    }
}