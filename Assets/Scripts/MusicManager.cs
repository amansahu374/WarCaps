using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;


#region Script Summary
//--------------------------------------
//this script is
//--------------------------------------
#endregion

public class MusicManager : MonoBehaviour
{
    #region Variable Declaration
    //--------------------------------------

    public AudioClip mainTheme;
    public AudioClip menuTheme;

    string sceneName;

    //--------------------------------------
    #endregion

    #region Unity's Method
    //--------------------------------------
    
	void Awake()
	{
	}

    void Start()
    {
        OnLevelWasLoaded(0);
    }

    void Update () 
	{
    }

    private void OnLevelWasLoaded(int level)
    {
        string newSceneName = SceneManager.GetActiveScene().name;
        if(newSceneName != sceneName)
        {
            sceneName = newSceneName;
            Invoke("PlayMusic", 0.2f);
        }
    }

    //--------------------------------------
    #endregion

    #region User Methods
    //--------------------------------------

    void PlayMusic()
    {
        AudioClip clipToPlay = null;

        if(sceneName == "Menu")
        {
            clipToPlay = menuTheme;
        }
        else if(sceneName == "Game")
        {
            clipToPlay = mainTheme;
        }

        if (clipToPlay)
        {
            AudioManager.instance.PlayMusic(clipToPlay, 2);
            Invoke("PlayMusic", clipToPlay.length);
        }
    }

    //--------------------------------------
    #endregion
}
