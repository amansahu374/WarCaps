using System.Collections;
using System.Collections.Generic;
using UnityEngine;


#region Script's Summary
//This script is spawning shell
#endregion
       
public class Shell : MonoBehaviour 
{
    #region Variable Declaration
    //--------------------Variable Declaration------------------------------

    Rigidbody myRigidBody;

    public float minForce;
    public float maxForce;

    float lifeTime = 4f;
    float fadeTime = 2f;

    //----------------------------------------------------------------------
    #endregion

    #region Unity's method
    //----------------------Unity's Method----------------------------------

    void Awake()
	{
       
	}

	void Start () 
	{
        myRigidBody = GetComponent<Rigidbody>();
        float force = Random.Range(minForce, maxForce);
        myRigidBody.AddForce(transform.right * force);
        myRigidBody.AddTorque(Random.insideUnitSphere * force);
        StartCoroutine(Fade());
    }
    
	void Update () 
	{

	}

    //----------------------------------------------------------------------
    #endregion

    #region User's Functions
    //----------------------User's Functions--------------------------------

    IEnumerator Fade()
    {
        yield return new WaitForSeconds(lifeTime);

        float percent = 0;
        float fadeSpeed = 1 / fadeTime;
        Material mat = GetComponent<Renderer>().material;
        Color initialColor = mat.color;

        while (percent < 1)
        {
            percent += Time.deltaTime * fadeSpeed;
            mat.color = Color.Lerp(initialColor, Color.clear, percent);
            yield return null;
        }
        Destroy(gameObject);
    }

    //----------------------------------------------------------------------

    #endregion
}
