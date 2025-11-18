using System.Collections;
using System.Collections.Generic;
using UnityEngine;


#region Script Summary
//--------------------------------------
//this script is
//--------------------------------------
#endregion

public class SoundLibrary : MonoBehaviour
{
    #region Variable Declaration
    //--------------------------------------
    
    [System.Serializable]
    public class SoundGroup
    {
        public string groupId;
        public AudioClip[] group;
    }

    public SoundGroup[] soundGroups;
    Dictionary<string, AudioClip[]> groupDictionary = new Dictionary<string, AudioClip[]>();

    //--------------------------------------
    #endregion

    #region Unity's Method
    //--------------------------------------
    
	void Awake()
	{
        foreach (SoundGroup soundG in soundGroups)
        {
            groupDictionary.Add(soundG.groupId, soundG.group);
        }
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
    
    public AudioClip GetClipFromName(string name)
    {
        if (groupDictionary.ContainsKey(name))
        {
            AudioClip[] sounds = groupDictionary[name];
            return sounds[Random.Range(0, sounds.Length)];
        }

        return null;
    }

    //--------------------------------------
    #endregion
}
