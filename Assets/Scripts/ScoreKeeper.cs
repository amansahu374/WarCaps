using System.Collections;
using System.Collections.Generic;
using UnityEngine;


#region Script's Summary
//This script is 
#endregion
       
public class ScoreKeeper : MonoBehaviour 
{
    #region Variable Declaration
    //--------------------Variable Declaration------------------------------

    public static int score { get; private set; }

    float lastEnemyKillTime;
    int streakCount;
    float streakExpiryTime = 1;

    //----------------------------------------------------------------------
    #endregion

    #region Unity's method
    //----------------------Unity's Method----------------------------------

    void Awake()
	{
        Enemy.OnDeathStatic += OnEnemyKilled;
        FindObjectOfType<Player>().OnDeath += OnPlayerDeath;
	}

	void Start () 
	{
        score = 0;
    }
    
	void Update () 
	{

	}

    //----------------------------------------------------------------------
    #endregion

    #region User's Functions
    //----------------------User's Functions--------------------------------

    void OnEnemyKilled()
    {
        if (Time.time < lastEnemyKillTime + streakExpiryTime)
        {
            streakCount++;
        }
        else
        {
            streakCount = 0;
        }

        lastEnemyKillTime = Time.time;

        score += 5 + (int)Mathf.Pow(2, streakCount);
    }

    void OnPlayerDeath()
    {
        Enemy.OnDeathStatic -= OnEnemyKilled;
    }

    //----------------------------------------------------------------------

    #endregion
}
