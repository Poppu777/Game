using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Player : MonoBehaviour
{
    private float speed = 1.0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // WSÉLÅ[Ç≈ëOå„ÇÃà⁄ìÆ
        var pos = transform.position;
        
        if (Input.GetKeyDown(KeyCode.W)) {
            pos.z -=speed;
        }

        if (Input.GetKeyDown(KeyCode.S)){
            pos.z += speed;
        }
    }
}
