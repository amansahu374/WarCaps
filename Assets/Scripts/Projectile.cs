using System.Collections;
using System.Collections.Generic;
using UnityEngine;


#region Script Summary
//--------------------------------------
//this script is controlling the bullet
//--------------------------------------
#endregion

public class Projectile : MonoBehaviour
{
    #region Variable Declaration
    //--------------------------------------

    public LayerMask collisionMask;
    public float speed = 10f;

    float skinWidth = .1f;
    private float damage = 1;
    float lifeTime = 3f;

    //--------------------------------------
    #endregion

    #region Unity's Method
    //--------------------------------------

    void Awake()
	{
	}

    void Start()
    {
        Destroy(gameObject, lifeTime);

        Collider[] initialCollision = Physics.OverlapSphere(transform.position, .1f, collisionMask);
        if(initialCollision.Length > 0)
        {
            OnHitObject(initialCollision[0], transform.position);
        }
    }

    void Update () 
	{
        float moveDistance = Time.deltaTime * speed;
        CheckCollision(moveDistance);
        transform.Translate(Vector3.forward * moveDistance);
	}

    //--------------------------------------
    #endregion

    #region User Methods
    //--------------------------------------
    
    public void SetSpeed(float speed)
    {
        this.speed = speed;
    }

    void CheckCollision(float moveDistance)
    {
        Ray ray = new Ray(transform.position, transform.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, moveDistance + skinWidth, collisionMask, QueryTriggerInteraction.Collide))
        {
            OnHitObject(hit.collider, hit.point);
        }
    }

    void OnHitObject(Collider c, Vector3 hitPoint)
    {
        IDamagable damagableObj = c.GetComponent<IDamagable>();

        if (damagableObj != null)
        {
            damagableObj.TakeHit(damage, hitPoint, transform.forward);
        }
        Destroy(gameObject);
    }

    //--------------------------------------
    #endregion
}
