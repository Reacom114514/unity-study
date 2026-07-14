using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class BoundaryGizmos : MonoBehaviour
{
    public float minX = -10f;
    public float maxX = 10f;
    public float minY = -5f;
    public float maxY = 5f;

    private void OnDrawGizmos()
    {
        // 计算矩形的中心点
        float centerX = (minX + maxX) / 2f;
        float centerY = (minY + maxY) / 2f;
        Vector3 center = new Vector3(centerX, centerY, 0);

        // 计算矩形的宽度和高度
        float width = maxX - minX;
        float height = maxY - minY;
        Vector3 size = new Vector3(width, height, 0);

        // 设置颜色并画线框
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(center, size);
    }
}