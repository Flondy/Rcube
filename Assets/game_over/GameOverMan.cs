using UnityEngine;
using System.Collections;

public class GameOverMan : MonoBehaviour {

	// Use this for initialization
	void Start () {
	
	}
	
	// Update is called once per frame
	void Update () {
	
	}

    public void DevBTN() {
        Application.OpenURL("www.flondy.com");
    }
    public void retryBTN()
    {
        Application.LoadLevel("game");
    }
    public void menuBTN()
    {
        Application.LoadLevel("menu");
    }
    public void quiteBTN()
    {
        Application.Quit();
    }
}
