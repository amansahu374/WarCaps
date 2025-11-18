using System.Collections;
using System.Collections.Generic;
using UnityEngine;


#region Script's Summary
//This script is firing muzzle effect
#endregion
       
public class MuzzleFlash : MonoBehaviour 
{
    #region Variable Declaration
    //--------------------Variable Declaration------------------------------

    public GameObject flashHolder;
    public Sprite[] flashSprites;
    public SpriteRenderer[] spriteRenderer;

    public float flashTime;

	//----------------------------------------------------------------------
	#endregion

	#region Unity's method
	//----------------------Unity's Method----------------------------------

	void Awake()
	{

	}

	void Start () 
	{
        Deactivate();
    }
    
	void Update () 
	{

	}

    //----------------------------------------------------------------------
    #endregion

    #region User's Functions
    //----------------------User's Functions--------------------------------

    public void Activate()
    {
        flashHolder.SetActive(true);

        int flashSpriteIndex = Random.Range(0, flashSprites.Length);
        for (int i = 0; i < spriteRenderer.Length; i++)
        {
            spriteRenderer[i].sprite = flashSprites[flashSpriteIndex];
        }

        Invoke("Deactivate", flashTime);
    }
    void Deactivate()
    {
        flashHolder.SetActive(false);
    }

    //----------------------------------------------------------------------

    #endregion
}
