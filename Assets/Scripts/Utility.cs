using System.Collections;
using System.Collections.Generic;
using UnityEngine;


#region Script's Summary
//This script contains utility functions
#endregion
       
public class Utility : MonoBehaviour 
{
	#region Variable Declaration
	//--------------------Variable Declaration------------------------------

	//----------------------------------------------------------------------
	#endregion


    #region User's Functions
    //----------------------User's Functions--------------------------------

    public static T[] ShuffleArray<T>(T[] array, int seed)
    {
        System.Random prng = new System.Random(seed);

        for (int i = 0; i < array.Length; i++)
        {
            int randomIndex = prng.Next(i, array.Length);

            T tempItem = array[randomIndex];
            array[randomIndex] = array[i];
            array[i] = tempItem;
        }

        return array;
    }

    //----------------------------------------------------------------------

    #endregion
}
