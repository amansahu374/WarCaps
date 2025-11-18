using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;


#region Script Summary
//--------------------------------------
//this script is managing enemy
//--------------------------------------
#endregion

public class Enemy : LivingEntity  
{
    #region Variable Declaration
    //--------------------------------------

    public enum State
    {
        idle, chasing, attack
    }

    public ParticleSystem deathEffect;
    public static event System.Action OnDeathStatic;

    NavMeshAgent pathfinder;
    Transform target;
    Material skinMaterial;
    Color originalColor;
    LivingEntity targetEntity;

    float attackDistanceThreshold = 1f;
    float timeBetweenAttack = 1f;
    float nextAttackTime;
    float damage = 1f;

    State currentState;
    float myCollisonRadius;
    float targetCollisionRadius;
    bool hasTarget;

    //--------------------------------------
    #endregion

    #region Unity's Method
    //--------------------------------------

    void Awake()
	{
        pathfinder = GetComponent<NavMeshAgent>();

        if (GameObject.FindGameObjectWithTag("Player") != null)
        {
            target = GameObject.FindGameObjectWithTag("Player").transform;
            targetEntity = target.GetComponent<LivingEntity>();
            targetEntity.OnDeath += OnTargetDeath;
        }
    }

    protected override void Start()
    {
        base.Start();

        if (target)
        {
            currentState = State.chasing;
            hasTarget = true;

            myCollisonRadius = transform.GetComponent<CapsuleCollider>().radius;
            targetCollisionRadius = target.GetComponent<CapsuleCollider>().radius;

            StartCoroutine(UpdatePath());
        }
    }

    void Update () 
	{
        if (hasTarget && Time.time > nextAttackTime)
        {
            float sqrDstToTarget = (target.position - transform.position).sqrMagnitude;

            if (sqrDstToTarget <= Mathf.Pow(attackDistanceThreshold + myCollisonRadius + targetCollisionRadius, 2)
                && currentState != State.attack)
            {
                nextAttackTime = Time.time + timeBetweenAttack;
                AudioManager.instance.PlaySound("Enemy Attack", transform.position);
                StartCoroutine(AttackRoutine());
            }
        }
	}

    //--------------------------------------
    #endregion

    #region User Methods
    //--------------------------------------

    public void SetCharacteristics(float moveSpeed, int hitsToKillPlayer, float enemyHealth, Color skinColor)
    {
        pathfinder.speed = moveSpeed;
        if (hasTarget)
            damage = Mathf.Ceil(targetEntity.startingHealth / hitsToKillPlayer);

        deathEffect.startColor = new Color(skinColor.r, skinColor.g, skinColor.b, 1);
        skinMaterial = GetComponent<Renderer>().material;
        startingHealth = enemyHealth;
        skinMaterial.color = skinColor;
        originalColor = skinMaterial.color;
    }

    public override void TakeHit(float damage, Vector3 hitPoint, Vector3 hitDirection)
    {
        AudioManager.instance.PlaySound("Impact", transform.position);
        if(damage >= health)
        {
            if (OnDeathStatic != null)
            {
                OnDeathStatic();
            }

            AudioManager.instance.PlaySound("Enemy Death", transform.position);
            Destroy(Instantiate(deathEffect.gameObject, hitPoint, Quaternion.identity), deathEffect.startLifetime);
        }

        base.TakeHit(damage, hitPoint, hitDirection);
    }

    IEnumerator AttackRoutine()
    {
        pathfinder.enabled = false;
        currentState = State.attack;

        Vector3 originalPosition = transform.position;
        Vector3 dirToTarget = (target.position - transform.position).normalized;
        dirToTarget = target.position - dirToTarget * myCollisonRadius;
        Vector3 attackPosition = target.position;

        skinMaterial.color = Color.red;

        float attackSpeed = 2;
        float percent = 0;
        bool hasAppliedDamage = false;

        while(percent <= 1)
        {
            if(percent > 0.5 && !hasAppliedDamage)
            {
                hasAppliedDamage = true;
                targetEntity.TakeHit(damage);
            }

            percent += Time.deltaTime * attackSpeed;
            float interpolation = (-Mathf.Pow(percent, 2) + percent) * 4;
            transform.position = Vector3.Lerp(originalPosition, attackPosition, interpolation);

            yield return null;
        }

        skinMaterial.color = originalColor;
        currentState = State.chasing;
        pathfinder.enabled = true;
    }

    IEnumerator UpdatePath()
    {
        float refreshRate = 0.25f;

        while (hasTarget)
        {
            if (currentState == State.chasing)
            {
                Vector3 dirToTarget = (target.position - transform.position).normalized;
                dirToTarget = target.position - dirToTarget * 
                    (myCollisonRadius + targetCollisionRadius + attackDistanceThreshold/2);

                if (!isDead)
                    pathfinder.SetDestination(dirToTarget);
            }

            yield return new WaitForSeconds(refreshRate);
        }
    }

    void OnTargetDeath()
    {
        hasTarget = false;
        currentState = State.idle;
    }

    //--------------------------------------
    #endregion
}
