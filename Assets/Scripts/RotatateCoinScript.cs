using Unity.Collections;
using UnityEngine;
using UnityEngine.UIElements;

public class RotatateCoinScript : MonoBehaviour
{
    private float x = 45;
    private float y = 45;
    private float z = 45;

    private float control = 0.4f;
    private bool upOrDown = true;
    private Vector3 currentRotation;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        x+=control;
        z+=control;
        if(upOrDown == true && z<55)
        {
            y+=control;
        }
        else if(upOrDown == true && z > 55)
        {
            y-=control;
            upOrDown = false;
        }
        else if(upOrDown ==false && z > 35)
        {
            y-=control;
        }
        else
        {
            upOrDown = true;
        }
        currentRotation.x = x;
        currentRotation.y = y;
        currentRotation.z = z;


        transform.rotation = Quaternion.Euler(currentRotation);
    }
}
