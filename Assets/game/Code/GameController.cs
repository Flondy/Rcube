using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System;

public class GameController : MonoBehaviour
{

    public bool debLog;

    public gameCONST gameConstCODE;
    public GameObject player;
    public playerBev playerBevCODE;


    public Text altiTXT;

    public float highestP;

    public bool recieveScore = false;
    public bool firstJump = true;



    public GameObject resBTN;


    public Camera mainCam;
    public float camMoveSpeed;

    void Awake()
    {
        //initCODES();
    }
    //void initCODES()
    //{
    //    gameConstantsCODE = this.GetComponent<gameCONST>();
    //    playerBevCODE = player.GetComponent<playerBev>();
    //}

    // Use this for initialization
    void Start()
    {

        //gameConstantsCODE.Log(deb, "HELLLO ????????????");

        //gameConstantsCODE.Log(deb, "ARRAYLIST");

        //gameConstantsCODE.Log(deb, plats.ToString());
    }

    // Update is called once per frame
    void Update()
    {
        //MOVE CAM SLOWLY UPWARDS
        mainCam.transform.Translate(Vector3.up * Time.deltaTime * camMoveSpeed, mainCam.transform);

        //KEYBOARD MAPPING
        if (Input.GetKeyUp(KeyCode.W) || Input.GetKeyUp(KeyCode.UpArrow))
        {
            //Debug.Log(gameConstantsCODE);
            //Debug.Log(playerBevCODE);
            playerBevCODE.Jump();
        }

        //MOVE LEFT VIA KBOARD
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
        {
            playerBevCODE.moveLeft();
        }
        //MOVE LEFT VIA PHONE ACCELO
        if (Input.acceleration.x < 0)
        {
            playerBevCODE.moveLeft();
        }

        //MOVE RIGHT VIA KBOARD
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
        {
            playerBevCODE.moveRight();
        }

        //MOVE RIGHT VIA PHONE ACCELO
        if (Input.acceleration.x > 0)
        {
            playerBevCODE.moveLeft();
        }

        if (Input.GetKeyUp(KeyCode.Backspace))
        {
            //Debug.Log(gameConstantsCODE);
            //Debug.Log(playerBevCODE);
            resetPos();
        }



        if (player.transform.position.y > highestP && recieveScore == true)
        {
            highestP = player.transform.position.y;
            double highestPtrimmed;
            highestPtrimmed = Math.Round(highestP, 1);
            //Debug.Log("´Trimmed Score: " + highestP);

            altiTXT.text = highestPtrimmed.ToString();
        }
    }




   void FixedUpdate() {
       
    }



    public void resetPos()
    {

        gameConstCODE.Log(this.ToString(), debLog, "Reset pressed");
        // Wenn Spieler auf erstem Untergrund zeige Button
        if(player.GetComponent<playerBev>().grounded == true && player.GetComponent<playerBev>().gIndicator == 1)
        {
            player.transform.position = new Vector3(0, 1, 0);

            gameConstCODE.Log(this.ToString(), debLog, "Pos resetted");
        }
        else if (gameConstCODE.debMODE == true)

        {

            player.transform.position = new Vector3(0, 1, 0);

            gameConstCODE.Log(this.ToString(), debLog, "Pos resetted");
        }
    }

    

}
