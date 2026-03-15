using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CamRot : MonoBehaviour
{
    public float TurnSpeed = 4.0f, LookSpeed = 2.0f;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    //convert mouse movement to camera rotation
    void LateUpdate()
    {
        float y = Input.GetAxis("Mouse X") * TurnSpeed;
        float x = Input.GetAxis("Mouse Y") * LookSpeed;


        transform.Rotate(0.0f, y, 0);
    }
}
