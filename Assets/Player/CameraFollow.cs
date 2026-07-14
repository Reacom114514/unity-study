using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    private Transform player;
    // Start is called before the first frame update
    void Start()
    {
        player=FindObjectOfType<EmperorBehavior>().transform;

    }

    // Update is called once per frame
    void LateUpdate()
    {
        Vector3 newPos = player.position;
        newPos.z= transform.position.z; // 保持相机的z轴位置不变

        transform.position = newPos;
    }
}
