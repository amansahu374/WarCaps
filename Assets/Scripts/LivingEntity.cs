using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


#region Script Summary
//--------------------------------------
//this script parent of all player and enemies
//--------------------------------------
#endregion

public class LivingEntity : MonoBehaviour, IDamagable
{
    #region Variable Declaration
    //--------------------------------------

    public float startingHealth;
    public System.Action OnDeath;

    public float health { get; protected set; }
    protected bool isDead;

    //--------------------------------------
    #endregion

    #region Unity's Method
    //--------------------------------------

    void Awake()
	{
	}

    protected virtual void Start()
    {
        health = startingHealth;
        isDead = false;
    }

    void Update () 
	{
	}

    //--------------------------------------
    #endregion

    #region User Methods
    //--------------------------------------

    public virtual void TakeHit(float damage, Vector3 hitPoint, Vector3 hitDirection)
    {
        TakeHit(damage);
    }

    public virtual void TakeHit(float damage)
    {
        health -= damage;

        if (health <= 0 && !isDead)
        {
            Die();
        }
    }

    [ContextMenu("Self Destruct")]
    public virtual void Die()
    {
        isDead = true;
        OnDeath?.Invoke();

        Destroy(gameObject);
    }

    //--------------------------------------
    #endregion
}
