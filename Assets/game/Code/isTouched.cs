using UnityEngine;
using System.Collections;

public class isTouched : MonoBehaviour {

    public bool touched = false;

	// Use this for initialization
	void Start () {
	
	}
	
	// Update is called once per frame
	void Update () {
	
	}

    void OnCollisionEnter(Collision col)
    {
        touched = true;
    }

    void OnCollisionStay(Collision col) {
        touched = true;
    }

    void OnCollisionExit(Collision col) {
        touched = true;
    }
}
