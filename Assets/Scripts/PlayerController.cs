using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


#region Script Summary
//--------------------------------------
//this script is
//--------------------------------------
#endregion

public class PlayerController : MonoBehaviour
{
    #region Variable Declaration
    //--------------------------------------

    private Vector3 velocity;

    private Rigidbody m_rigidbody;

    //--------------------------------------
    #endregion

    #region Unity's Method
    //--------------------------------------
    
	void Awake()
	{
        m_rigidbody = GetComponent<Rigidbody>();
    }

    void Start()
    {
    }

    void Update () 
	{
	}

    void FixedUpdate()
    {
        m_rigidbody.MovePosition(m_rigidbody.position + velocity * Time.deltaTime);
    }


    //--------------------------------------
    #endregion

    #region User Methods
    //--------------------------------------

    public void Move(Vector3 _velocity)
    {
        velocity = _velocity;
    }

    internal void LookAt(Vector3 point)
    {
        point.y = transform.position.y;
        transform.LookAt(point);
    }

    //--------------------------------------
    #endregion
}
