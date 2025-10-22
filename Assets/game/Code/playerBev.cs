using UnityEngine;
using System.Collections;

public class playerBev : MonoBehaviour {

    public bool debLog;

    public GameObject GM;
    public gameCONST gameConstantsCODE;
    public GameController gameControllerCODE;

    public GameObject player;

    public PlatBev platBevCODE;

    public Camera mainCam;


    public float jumpHeight;
    public bool grounded;

    Rigidbody pr;

    public float fallSpeed;

    //FOR ONLY ADD FORCE ONCE BY REACHING HIGHEST JUMPPOINT
    public bool speeded = false;

    public int gIndicator = 0;
    public int relToPlat = 0;
    public GameObject relPlat;

    public bool COL_ENTER;
    public bool COL_STAY;

    public int moveSpeed;


    void Awake()
    {
        //initCODES();
        gameConstantsCODE.Log(this.ToString(), debLog, "RUNNED");
    }

    //void initCODES()
    //{
    //    gameConstantsCODE = GM.GetComponent<gameCONST>();
    //    gameControllerCODE = GM.GetComponent<GameController>();
    //}

	// Use this for initialization
	void Start () {
        pr = player.GetComponent<Rigidbody>();
	
	}
	
	// Update is called once per frame
	void Update () {
	
	}

    void FixedUpdate()
    {
        // UM HÖCHSTEN PUNKT IM SPRUNG ZU ERMITTELN UND SCHNELLER ZU FALLEN
        if (grounded != true && pr.velocity.y < 0f && speeded == false)
        {
            
            speedUp();
        }
        //UM AUF PLATFORM ZU BLEIBEN
        //NACHTRAG: HAT SICH ERLEDIGT DA DURCH "ANIMATE PHYSICS" ANIMATION GEREGELT WIRD
        //if(relToPlat == 1) {
        //    if(relPlat != null)
        //    {

        //        //Debug.Log("NICHT NULL");
        //    }
            //Debug.Log("relPlat= " + relPlat.name);
            //player.transform.position = new Vector3(relPlat.transform.position.x, 0, 0);
        }
    

    void speedUp() {
        pr.AddForce(Vector3.down * fallSpeed);
        speeded = true;
    }

    //WENN IRGENDWAS BERÜHRT ODER AUF ETWAS STEHT
    void OnCollisionEnter(Collision col)
    {
        if (col.gameObject.name == "LoseTrigger")
        {
            gameConstantsCODE.Log(this.ToString(), debLog, "GAME OVER");
            Application.LoadLevel("game_over");
        }
        //WENN AKTUELLER UNTERGRUND EINE PLATFORM
        if (isPlat(col))
        {
            COL_ENTER = true;
            //DEAKTIVIERT DA NUR AKTIV WERDEN SOLL WENN MAN SICHER AUF DER PLATFORM LANDET
            //relToPlat = 1;
            //relPlat = col.gameObject;

            gameConstantsCODE.Log(this.ToString(), debLog, "col = " + col.gameObject.name + " relPlat =" + relPlat.name);
        }
        else if(col.gameObject.name == "Ground") {
            gIndicator = 1;
            speeded = false;
            grounded = true;
        }
        else
        {

            speeded = false;
            grounded = true;
        }
        //Debug.Log("Player touches Gameobject: " + col.gameObject.name);
    }

    //WENN KONTAKT BLEIBT (ODER SO ^^)
    void OnCollisionStay(Collision col)
    {

        //gameConstantsCODE.Log(this.ToString(), deb, "ON COL STAY !!!");
        if (isPlat(col))
        //if(col.gameObject.name == "Ground")
        {
            //AKTIVIERE CAMERA SPEED
            gameControllerCODE.camMoveSpeed = 0.2f;
            //SET VALUES RIGHT 4 NICE GAMEPLAY
            COL_STAY = true;
            relToPlat = 1;
            relPlat = col.gameObject;
            speeded = false;
            grounded = true;
            gameConstantsCODE.Log(this.ToString(), debLog, "ON COL STAY !!! PLAT");
        }
    }

//WERTE ÄNDERN WENN NICHTSMEHR BERÜHRT WIRD
    void OnCollisionExit(Collision col)
    {

        COL_ENTER = false;
        COL_STAY = false;
        if(isPlat(col)) {
            relToPlat = 0;
            relPlat = null;

            gameConstantsCODE.Log(this.ToString(), debLog, "PLATFORM VERLASSEN");
        }

        //Debug.Log("ES SIND PLATFORMEN VORHANDEN");
        //Physics.gravity = 3;
       //pr.AddForce(Physics.gravity * pr.mass);
        gIndicator = 0;
        grounded = false;
        showR();
    }

    void showR() {
        Physics.Raycast(mainCam.transform.position, Vector3.forward);
        Debug.DrawLine(player.transform.position, Vector3.up, Color.cyan);
 //float thickness = 1f; //<-- Desired thickness here.
 //Vector3 origin = mainCam.transform.position;
 //Vector3 direction = mainCam.transform.TransformDirection(Vector3.forward);
 //Physics.SphereCast(origin, thickness, direction, out hit));

        }

    public void Jump()
    {

        if (grounded == true)
        {

            pr.AddForce(Vector3.up * jumpHeight);
            //pr.AddForce(new Vector3(0, 1000, 0));
        }




        else
        {
            //Debug.Log("Kann nicht springen, da Spieler in der Luft");
        }

    }

    public void moveLeft()
    {


        pr.AddForce(Vector3.left * moveSpeed);
        //if (grounded == true)
        //{

        //    pr.AddForce(Vector3.left * moveSpeed);
        //    //pr.AddForce(new Vector3(0, 1000, 0));
        //}




        //else
        //{
        //    //Debug.Log("Kann nicht bewegen, da Spieler in der Luft");
        //}
    }

    public void moveRight()
    {
        pr.AddForce(Vector3.right * moveSpeed);
        //if (grounded == true)
        //{

        //    pr.AddForce(Vector3.right * moveSpeed);
        //    //pr.AddForce(new Vector3(0, 1000, 0));
        //}




        //else
        //{
        //    //Debug.Log("Kann nicht bewegen, da Spieler in der Luft");
        //}
    }

    //IS ACTUAL GROUND PLATFORM ?
    public bool isPlat(Collision col)
    {
        //Debug.Log(gameControllerCODE);

        //Debug.Log(platBevCODE.plats);
        //WENN ARRAY NICHT LEER
        //COUNT WEGLASSEN DA NICHT VERFÜGBAR BEI NICHT INITIALISIERTEM ARRAY
        if (platBevCODE.plats != null)
        {
            //Debug.Log("ES SIND PLATFORMEN VORHANDEN");
            foreach (GameObject plat in platBevCODE.plats)
            {
                // WENN UNTERGRUND EINE PLATFORM
                //FOR EACH DURCH ARRAY (WEIL JEDE PLATFORM DURCH NAMEN IDENTIFIZIERT WERDEN MÜSSEN)
                if (plat.name == col.gameObject.name)
                {
                    //WENN BERÜHRTE PLATFORM DIE OBERSTE PLATFORM IST
                    if(platBevCODE.curPlat == col.gameObject) {
                        gameConstantsCODE.Log(this.ToString(), debLog, "OBERSE PLATFORM BERÜHRT");
                    }
                    else {
                        //gameConstantsCODE.Log(this.ToString(), deb, plat.name + " berührt !");
                    }
                    //WEISE AKTUELLE PLATFORM ZU
                    relPlat = plat;
                    return true;
                }
            }
            return false;
        }
        else
        {
            gameConstantsCODE.Log(this.ToString(), debLog, "ES SIND KEINE PLATFORMEN VORHANDEN");
            gameConstantsCODE.Log(this.ToString(), debLog, "BAD BEHAVIOUR");
            return false;
        }
    }
}
