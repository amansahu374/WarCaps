using System.Collections;
using System.Collections.Generic;
using UnityEngine;


#region Script Summary
//--------------------------------------
//this script is managing audio
//--------------------------------------
#endregion

public class AudioManager : MonoBehaviour
{
    #region Variable Declaration
    //--------------------------------------
    
    public enum AudioChannel { Master, Sfx, Music}

    public float masterVolumePercent { get; private set;}
    public float sfxVolumePercent { get; private set; }
    public float musicVolumePercent { get; private set;}

    AudioSource sfx2DSource;
    AudioSource[] musicSources;
    int activeMusicSourceIndex;

    public static AudioManager instance;
    Transform audioListener;
    Transform playerT;
    SoundLibrary library;

    //--------------------------------------
    #endregion

    #region Unity's Method
    //--------------------------------------
    
	void Awake()
	{
        if(instance != null)
        {
            Destroy(this.gameObject);
        }
        else
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }


        library = GetComponent<SoundLibrary>();
        musicSources = new AudioSource[2];
        for (int i = 0; i < musicSources.Length; i++)
        {
            GameObject newMusinSource = new GameObject("Music Source " + (i + 1));
            musicSources[i] = newMusinSource.AddComponent<AudioSource>();
            musicSources[i] = newMusinSource.AddComponent<AudioSource>();
            newMusinSource.transform.parent = transform;
        }

        GameObject newsfx2DSource = new GameObject("2d sfx Source");
        sfx2DSource = newsfx2DSource.AddComponent<AudioSource>();
        newsfx2DSource.transform.parent = transform;

        audioListener = FindObjectOfType<AudioListener>().transform;

        if (FindObjectOfType<Player>())
            playerT = FindObjectOfType<Player>().transform;


        masterVolumePercent = PlayerPrefs.GetFloat("master vol", 1);
        sfxVolumePercent = PlayerPrefs.GetFloat("sfx vol", 1);
        musicVolumePercent = PlayerPrefs.GetFloat("music vol", 1);
    }

    void Start()
    {
    }

    void Update () 
	{
        if(playerT != null)
        {
            audioListener.position = playerT.position;
        }
	}

    //--------------------------------------
    #endregion

    #region User Methods
    //--------------------------------------
    
    public void SetVolume(float volumePercent, AudioChannel channel)
    {
        switch (channel)
        {
            case AudioChannel.Master:
                masterVolumePercent = volumePercent;
                break;
            case AudioChannel.Sfx:
                sfxVolumePercent = volumePercent;
                break;
            case AudioChannel.Music:
                musicVolumePercent = volumePercent;
                break;
        }

        foreach (var item in musicSources)
        {
            item.volume = musicVolumePercent * masterVolumePercent;
        }

        PlayerPrefs.SetFloat("master vol", masterVolumePercent);
        PlayerPrefs.SetFloat("sfx vol", sfxVolumePercent);
        PlayerPrefs.SetFloat("music vol", musicVolumePercent);
        PlayerPrefs.Save();
    }

    public void PlayMusic(AudioClip clip, float fadeDuration = 1)
    {
        activeMusicSourceIndex = 1 - activeMusicSourceIndex;
        musicSources[activeMusicSourceIndex].clip = clip;
        musicSources[activeMusicSourceIndex].Play();

        StartCoroutine(AnimateMusicCrossfade(fadeDuration));
    }

    public void PlaySound(AudioClip clip, Vector3 pos)
    {
        if(clip != null)
            AudioSource.PlayClipAtPoint(clip, pos);
    }

    public void PlaySound2D(string soundName)
    {
        sfx2DSource.PlayOneShot(library.GetClipFromName(soundName), sfxVolumePercent * masterVolumePercent);
    }

    public void PlaySound(string soundName, Vector3 pos)
    {
        PlaySound(library.GetClipFromName(soundName), pos);
    }

    IEnumerator AnimateMusicCrossfade(float duration)
    {
        float percent = 0;

        while (percent < 1)
        {
            percent += Time.deltaTime * 1 / duration;
            musicSources[activeMusicSourceIndex].volume = 
                Mathf.Lerp(0, musicVolumePercent * masterVolumePercent, percent);
            musicSources[1 - activeMusicSourceIndex].volume = 
                Mathf.Lerp(musicVolumePercent * masterVolumePercent,0 , percent);
            yield return null;
        }
    }

    //--------------------------------------
    #endregion
}
