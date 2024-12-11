using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class GravityController : MonoBehaviour
{
    public float gravityStrength = 9.81f;
    public Vector2 gravityUpDirection = new Vector2(0, -1);

    void FixedUpdate()
    {
        Physics2D.gravity = -(gravityUpDirection * gravityStrength);
    }
}
