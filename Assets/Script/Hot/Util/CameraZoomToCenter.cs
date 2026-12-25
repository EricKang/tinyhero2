using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraZoomToCenter : MonoBehaviour
{
    [Range(0.1f, 2f)]
    public float zoomFactor = 1f; // 缩放因子，小于1表示向中心缩放

    private Camera cam;
    Matrix4x4 originalProj;
    void Start()
    {
        cam = GetComponent<Camera>();
        originalProj = cam.projectionMatrix;
    }

    void Update()
    {
        // 获取原始投影矩阵
        //Matrix4x4 originalProj = cam.projectionMatrix;

        // 创建缩放矩阵（只在X轴上缩放）
        Matrix4x4 scaleMatrix = Matrix4x4.Scale(new Vector3(zoomFactor, 1f, 1f));

        // 计算偏移量，使缩放后图像保持在中心
        float offsetX = (1 - zoomFactor) * 0.5f;
        Matrix4x4 translationMatrix = Matrix4x4.Translate(new Vector3(offsetX, 0, 0));

        // 应用变换到投影矩阵
        Matrix4x4 modifiedProj = originalProj * translationMatrix * scaleMatrix;

        // 设置相机使用自定义投影矩阵
        cam.projectionMatrix = modifiedProj;
    }

    void OnDisable()
    {
        // 恢复原始投影矩阵
        if (cam != null)
        {
            cam.ResetProjectionMatrix();
        }
    }
}
