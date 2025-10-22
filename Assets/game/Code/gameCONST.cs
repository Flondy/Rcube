using UnityEngine;
using System.Collections;

public class gameCONST : MonoBehaviour {

    public bool codesACTIVE;
    public bool debMODE;

    public gameCONST gameConstCODE;
    public GameController gameControllerCODE;
    public GameObject player;
    public playerBev playerBevCODE;

    public bool debLogGlob;



    //void initCODES()
    //{
    //        gameControllerCODE = this.GetComponent<GameController>();
    //        playerBevCODE = player.GetComponent<playerBev>();
    //}

    void OnEnable()
    {

    }


	//NICHT HIER DA SONST EVNTL. ON START AUS ANDEREN CODES ÄNDERUNGEN VORNIMMT
	void Start () {
        //WENN NICHT DEBUG MODUS DEAKTIVIERE RIGIDBODY UND ERLAUBE GAME OVER
        if(debMODE == false) {

        }
	}
	
	// Update is called once per frame
	void Update () {

	}

    public void triggerCode()
    {
        if (!codesACTIVE)
        {
            Debug.Log("CODE BEHAVIOUR IS DISABLED");
            debLogGlob = true;
            gameControllerCODE.enabled = false;
            playerBevCODE.enabled = false;
            gameConstCODE.enabled = false;
            //GLOBAL INIT CODE DA METHODE VON DORT AUSGEFÜHRT WIRD
            this.enabled = false;
        }
        else
        {
            Debug.Log("CODE BEHAVIOUR IS ENABLED");
            gameControllerCODE.enabled = true;
            playerBevCODE.enabled = true;
            this.enabled = false;
        }
    }

    public void Log(string origin, bool debLog, string logMes)
    {
        if (debLog && debLogGlob)
        {
            //THIS.NAME UM ERSICHTLICH ZU MACHEN WOHER DIE MESSAGE STAMMT
            //Debug.Log(origin + " " +logMes);
        }
        else if(!debLog && debLogGlob) {
            Debug.Log("debLog ist nicht aktiv");
        }
        else if (!debLogGlob && debLog)
        {
            Debug.Log("debLogGlobal ist nicht aktiv");
        }
        else if (debLogGlob && debLog)
        {
            Debug.Log("debLogGlobal und debLog sind nicht aktiv");
        }
    }


}
