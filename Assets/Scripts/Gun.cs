using System.Collections;
using System.Collections.Generic;
using UnityEngine;


#region Script Summary
//--------------------------------------
//this script is managing the gun and its properties
//--------------------------------------
#endregion

public class Gun : MonoBehaviour
{
    #region Variable Declaration
    //--------------------------------------

    public enum FireMode {Auto, Burst, Single}
    public FireMode fireMode;

    public Transform[] projectileSpawn;
    public Projectile projectile;
    public float msBetweenShot = 100;
    public float muzzleVelocity = 35;
    public int burstCount = 3;
    public int projectilePerMag;
    public float reloadTime = .3f;

    public Vector2 kickMinMax = new Vector2(.05f, .2f);
    public Vector2 recoilAngleMinMax = new Vector2(3, 5);
    public float recoilMoveSettleTime = .1f;
    public float recoilRotationSettleTime = .1f;

    public Transform shell;
    public Transform shellEjection;
    public AudioClip shootAudio;
    public AudioClip reloadAudio;

    private float nextShotTime;
    MuzzleFlash muzzleFlash;
    private bool TriggerReleasedSinceLastShot;
    int shotRemainingInBurst;
    int projectilesRemainingInMag;
    bool isReloading;

    Vector3 recoilSmoothDampVelocity;
    float recoilRotSmoothDampVelocity;
    float recoilAngle;

    //--------------------------------------
    #endregion

    #region Unity's Method
    //--------------------------------------

    void Awake()
	{
        muzzleFlash = GetComponent<MuzzleFlash>();
	}

    void Start()
    {
        shotRemainingInBurst = burstCount;
        projectilesRemainingInMag = projectilePerMag;
    }

    void LateUpdate () 
	{
        transform.localPosition = Vector3.SmoothDamp
            (transform.localPosition, Vector3.zero, ref recoilSmoothDampVelocity, recoilMoveSettleTime);
        recoilAngle = Mathf.SmoothDamp(recoilAngle, 0, ref recoilRotSmoothDampVelocity, recoilRotationSettleTime);
        transform.localEulerAngles += Vector3.left * recoilAngle;

        if (!isReloading && projectilesRemainingInMag == 0)
            Reload();
	}

    //--------------------------------------
    #endregion

    #region User Methods
    //--------------------------------------
    
    public void Shoot()
    {
        if(!isReloading && Time.time > nextShotTime && projectilesRemainingInMag > 0)
        {
            if(fireMode == FireMode.Burst)
            {
                if (shotRemainingInBurst == 0)
                    return;
                else
                    shotRemainingInBurst--;
            }
            else if(fireMode == FireMode.Single)
            {
                if (!TriggerReleasedSinceLastShot)
                    return;
            }
            for (int i = 0; i < projectileSpawn.Length; i++)
            {
                if (projectilesRemainingInMag == 0)
                {
                    break;
                }
                projectilesRemainingInMag--;
                nextShotTime = Time.time + msBetweenShot / 1000;
                Projectile newProjectile = Instantiate
                    (projectile, projectileSpawn[i].position, projectileSpawn[i].rotation);
                newProjectile.SetSpeed(muzzleVelocity);

            }
            Instantiate(shell, shellEjection.position, shellEjection.rotation);
            muzzleFlash.Activate();
            transform.localPosition -= Vector3.forward * Random.Range(kickMinMax.x, kickMinMax.y);
            recoilAngle += Random.Range(recoilAngleMinMax.x, recoilAngleMinMax.y);
            Mathf.Clamp(recoilAngle, 0, 30);
            AudioManager.instance.PlaySound(shootAudio, transform.position);
        }
    }

    public void Reload()
    {
        if (!isReloading && projectilesRemainingInMag != projectilePerMag)
        {
            StartCoroutine(AnimateReload());
            AudioManager.instance.PlaySound(shootAudio, transform.position);
        }
    }

    IEnumerator AnimateReload()
    {
        isReloading = true;
        yield return new WaitForSeconds(.3f);

        float reloadSpeed = 1f / reloadTime;
        float percent = 0;
        Vector3 initalRot = transform.localEulerAngles;
        float maxReloadAngle = 100;

        while (percent < 1)
        {
            percent += Time.deltaTime * reloadSpeed;
            float interpolation = (-Mathf.Pow(percent, 2) + percent)* 4;
            float reloadAngle = Mathf.Lerp(0, maxReloadAngle, interpolation);
            transform.localEulerAngles = initalRot + Vector3.left * reloadAngle;
        }

        isReloading = false;
        projectilesRemainingInMag = projectilePerMag;
    }

    public void Aim(Vector3 aimPoint)
    {
        if(!isReloading)
            transform.LookAt(aimPoint);
    }

    public void OnTriggerHold()
    {
        Shoot();
        TriggerReleasedSinceLastShot = false;
    }

    
    public void OnTriggerReleased()
    {
        TriggerReleasedSinceLastShot = true;
        shotRemainingInBurst = burstCount;
    }
    

    //--------------------------------------
    #endregion
}
