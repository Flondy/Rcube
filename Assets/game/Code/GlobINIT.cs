using UnityEngine;
using System.Collections;

public class GlobINIT : MonoBehaviour {

    public gameCONST gameConstCODE;
    public GameController gameControllerCODE;
    public GameObject player;
    public playerBev playerBevCODE;
    public GameObject platContainer;
    public PlatBev platBevCODE;

	//HAVE TO BE DONE BEFORE START RUNS
	void Awake () {
        gameConstCODE = this.GetComponent<gameCONST>();
        gameControllerCODE = this.GetComponent<GameController>();
        playerBevCODE = player.GetComponent<playerBev>();
        platBevCODE = platContainer.GetComponent<PlatBev>();
        initCODES();
        gameConstCODE.triggerCode();
	}

    void initCODES()
    {
        //INIT FOR gameCONST CODE
        gameConstCODE.gameConstCODE = gameConstCODE; //MUSS SEIN DA TRIGGER CODE VON HIER AUSGEFÜHRT WIRD 
        gameConstCODE.gameControllerCODE = gameControllerCODE;
        gameConstCODE.playerBevCODE = playerBevCODE;

        //INIT FOR gameController CODE
        gameControllerCODE.gameConstCODE = gameConstCODE;
        gameControllerCODE.playerBevCODE = playerBevCODE;

        //INIT FOR playerBev CODE
        playerBevCODE.gameConstantsCODE = gameConstCODE;
        playerBevCODE.gameControllerCODE = gameControllerCODE;
        playerBevCODE.platBevCODE = platBevCODE;

        //INIT FOR platBev CODE
        platBevCODE.gameConstCODE = gameConstCODE;
        platBevCODE.gameControllerCODE = gameControllerCODE;
        platBevCODE.playerBevCODE = playerBevCODE;
    }

	// Update is called once per frame
	void Update () {
	
	}
}
