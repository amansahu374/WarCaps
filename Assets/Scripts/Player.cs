using System.Collections;
using System.Collections.Generic;
using UnityEngine;


#region Script Summary
//--------------------------------------
//this script is taking player input and passing it to other script
//--------------------------------------
#endregion

[RequireComponent(typeof(PlayerController))]
[RequireComponent(typeof(GunController))]
public class Player : LivingEntity
{
    #region Variable Declaration
    //--------------------------------------

    public float moveSpeed = 2;
    public CrossHair crossHair;

    private PlayerController m_playerController;
    private GunController gunController;
    private Camera mainCamera;

    //--------------------------------------
    #endregion

    #region Unity's Method
    //--------------------------------------

    void Awake()
	{
        m_playerController = GetComponent<PlayerController>();
        gunController = GetComponent<GunController>();
        mainCamera = Camera.main;
        FindObjectOfType<Spawner>().OnNewWave += OnNewWave;
    }

    protected override void Start()
    {
        base.Start();
    }

    void Update () 
	{
        //get input from player
        Vector3 inputValue = new Vector3(Input.GetAxisRaw("Horizontal"),
            0, Input.GetAxisRaw("Vertical"));
        inputValue = inputValue.normalized * moveSpeed;

        m_playerController.Move(inputValue);

        //get direction from player
        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
        Plane groundPlane = new Plane(Vector3.up, Vector3.up * gunController.GunHeight);
        float distance;

        if(groundPlane.Raycast(ray, out distance)){
            Vector3 point = ray.GetPoint(distance);
            //Debug.DrawRay(ray.origin, point, Color.red);
            m_playerController.LookAt(point);
            crossHair.transform.position = point;
            crossHair.DetectTargets(ray);
            if((new Vector2(point.x, point.z) - 
                new Vector2(transform.position.x, transform.position.z)).sqrMagnitude > 1.5f)
                gunController.Aim(point);
        }

        //get firing instruction
        if (Input.GetMouseButton(0))
        {
            gunController.OnTriggerHold();
        }
        if (Input.GetMouseButtonUp(0))
        {
            gunController.OnTriggerRelease();
        }
        if (Input.GetKeyDown(KeyCode.R))
        {
            gunController.Reload();
        }

        if(transform.position.y < -10)
        {
            TakeHit(health);
        }
	}

    //--------------------------------------
    #endregion

    #region User Methods
    //--------------------------------------

    public override void Die()
    {
        AudioManager.instance.PlaySound2D("Player Death");
        base.Die();
    }

    public void OnNewWave(int waveNumber)
    {
        health = startingHealth;
        gunController.EquipGun(waveNumber - 1);
    }

    //--------------------------------------
    #endregion
}
