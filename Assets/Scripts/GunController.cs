using System.Collections;
using System.Collections.Generic;
using UnityEngine;


#region Script Summary
//--------------------------------------
//this script is controlling the current weapon of player
//--------------------------------------
#endregion

public class GunController : MonoBehaviour
{
    #region Variable Declaration
    //--------------------------------------

    public Transform weaponHold;
    public Gun[] allGuns;

    private Gun equippedGun;
    public float GunHeight
    {
        get { return weaponHold.position.y; }
    }


    //--------------------------------------
    #endregion

    #region Unity's Method
    //--------------------------------------

    void Awake()
	{
        
	}

    void Start()
    {

    }

    void Update () 
	{
	}

    //--------------------------------------
    #endregion

    #region User Methods
    //--------------------------------------
    
    public void EquipGun(Gun gunToEquip)
    {
        if (equippedGun)
            Destroy(equippedGun.gameObject);

        equippedGun = Instantiate(gunToEquip, weaponHold.position, weaponHold.rotation, weaponHold);
    }

    public void EquipGun(int weaponIndex)
    {
        EquipGun(allGuns[weaponIndex]);
    }

    public void OnTriggerHold()
    {
        if (equippedGun)
        {
            equippedGun.OnTriggerHold();
        }
    }

    public void OnTriggerRelease()
    {
        if (equippedGun)
        {
            equippedGun.OnTriggerReleased();
        }
    }

    public void Aim(Vector3 aimPoint)
    {
        if (equippedGun)
        {
            equippedGun.Aim(aimPoint);
        }
    }
    
    public void Reload()
    {
        if (equippedGun)
        {
            equippedGun.Reload();
        }
    }

    //--------------------------------------
    #endregion
}
