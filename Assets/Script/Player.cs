using UnityEngine;
using System.Collections;
using System.Collections.Generic;


public class Player : MonoBehaviour
{
    private float speed = 0.1f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // WSキーで前後の移動
        var pos = transform.position;
        
        if (Input.GetKey(KeyCode.W)) {
            pos.z -=speed;
        }

        if (Input.GetKey(KeyCode.S)){
            pos.z += speed;
        }

        // 計算した座標で更新する
        transform.position = pos;
    }
}
