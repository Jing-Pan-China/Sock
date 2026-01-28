using System.Collections;
using System.Collections.Generic;
using UnityEngine;




public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;

    void Update()
    {
        float h = Input.GetAxis("Horizontal"); // A / D
        float v = Input.GetAxis("Vertical");   // W / S


        Vector3 camForward = Camera.main.transform.forward;
        Vector3 camRight   = Camera.main.transform.right;

        camForward.y = 0;
        camRight.y = 0;

       

        Vector3 move = camForward * v + camRight * h;

        // Vector3 move = new Vector3(h, 0f, v);
    
        transform.position += move * moveSpeed * Time.deltaTime;
    }
}