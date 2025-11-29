using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ball : MonoBehaviour
{
    private Rigidbody m_Rigidbody;
    public float speedMultiplier = 3.0f;
    public float speedOnCollision = 1.0f;
    public float addForce= 1.0f;

    void Start()
    {
        m_Rigidbody = GetComponent<Rigidbody>();

    }
    
    private void OnCollisionExit(Collision other)
    {
        var velocity = m_Rigidbody.linearVelocity;
        
        //after a collision we accelerate a bit
        velocity += velocity.normalized * speedOnCollision;
        
        //check if we are not going totally vertically as this would lead to being stuck, we add a little vertical force
        if (Vector3.Dot(velocity.normalized, Vector3.up) < 0.1f)
        {
            velocity += velocity.y > 0 ? Vector3.up * addForce : Vector3.down * addForce;
        }

        //max velocity
        if (velocity.magnitude > 3.0f)
        {
            velocity = velocity.normalized * speedMultiplier;
        }

        m_Rigidbody.linearVelocity = velocity;
    }
}
