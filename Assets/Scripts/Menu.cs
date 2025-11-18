using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


#region Script Summary
//--------------------------------------
//this script is managing menu
//--------------------------------------
#endregion

public class Menu : MonoBehaviour
{
    #region Variable Declaration
    //--------------------------------------

    public GameObject mainMenuHolder;
    public GameObject optionsMenuHolder;

    public Slider[] volumeSliders;
    public Toggle[] resolutionToggle;
    public Toggle fullscreenToggle;
    public int[] screenWidths;

    int activeScreenResIndex;

    //--------------------------------------
    #endregion

    #region Unity's Method
    //--------------------------------------
    
	void Awake()
	{
	}

    void Start()
    {
        activeScreenResIndex = PlayerPrefs.GetInt("screen res index");
        bool isFullscreen = (PlayerPrefs.GetInt("fullscreen") == 1) ? true : false;

        volumeSliders[0].value = AudioManager.instance.masterVolumePercent;
        volumeSliders[1].value = AudioManager.instance.musicVolumePercent;
        volumeSliders[2].value = AudioManager.instance.sfxVolumePercent;

        for (int i = 0; i < resolutionToggle.Length; i++)
        {
            resolutionToggle[i].isOn = i == activeScreenResIndex;
        }

        fullscreenToggle.isOn = isFullscreen;
        SetFullScreen(isFullscreen);
    }

    //--------------------------------------
    #endregion

    #region User Methods
    //--------------------------------------
    
    public void Play()
    {
        SceneManager.LoadScene("Game");
    }
    
    public void Quit()
    {
        Application.Quit();
    }
    
    public void OptionMenu()
    {
        mainMenuHolder.SetActive(false);
        optionsMenuHolder.SetActive(true);
    }
    
    public void MainMenu()
    {
        mainMenuHolder.SetActive(true);
        optionsMenuHolder.SetActive(false);
    }
    
    public void SetScreenResolution(int i)
    {
        if (resolutionToggle[i].isOn)
        {
            activeScreenResIndex = i;
            float aspectRatio = 16 / 9;
            Screen.SetResolution(screenWidths[i], (int)(screenWidths[i] / aspectRatio), false);
            PlayerPrefs.SetInt("screen res index", activeScreenResIndex);
            PlayerPrefs.Save();
        }
    }
    
    public void SetFullScreen(bool isFullScreen)
    {
        for (int i = 0; i < resolutionToggle.Length; i++)
        {
            resolutionToggle[i].interactable = !isFullScreen;
        }

        if (isFullScreen)
        {
            Resolution[] allRes = Screen.resolutions;
            Resolution maxRes = allRes[allRes.Length - 1];
            Screen.SetResolution(maxRes.width, maxRes.height, true);
        }
        else
        {
            SetScreenResolution(activeScreenResIndex);
        }

        PlayerPrefs.SetInt("fullscreen", (isFullScreen) ? 1 : 0);
        PlayerPrefs.Save();
    }
    
    public void SetMasterVolume(float value)
    {
        AudioManager.instance.SetVolume(value, AudioManager.AudioChannel.Master);
    }
    public void SetMusicVolume(float value)
    {
        AudioManager.instance.SetVolume(value, AudioManager.AudioChannel.Music);
    }
    public void SetSfxVolume(float value)
    {
        AudioManager.instance.SetVolume(value, AudioManager.AudioChannel.Sfx);
    }

    //--------------------------------------
    #endregion
}
