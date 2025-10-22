using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class PlatBev : MonoBehaviour
{
    public bool debLog;
    //ERSTE PLATFORM MUSS IM EDITOR SEIN DA CODE DAVON AUSGEHT
    //SONST EXISTIERT KEIN ARRAY WENN ERSTE PLATFORM INSTANZIIERT WERDEN WÜRDE 
    //WAS ECXEPTION BEDEUTEN WÜRDE

    //NACHTRAG: DA CODE JETZT AUF EINEM LEEREN CONTAINER WELCHE DIE PLATFORMEN BEINHALTEN SOLL ALS COMPONENT IST
    //MUSS NUN AUCH DIE ERSTE PLATFORM INSTANZIIERT WERDEN.

    //BESSER DA SONST JEDE PLATFORM UPDATE UND ALLE DIESE FUNKTIONEN AUSFÜHREN WÜRDE
    public GameObject GM;
    public gameCONST gameConstCODE;
    public GameController gameControllerCODE;

    public GameObject player;
    public playerBev playerBevCODE;


    public GameObject platPref;

    public GameObject curPlat;
    //GENERISCHER TYP BESSER
    //public ArrayList plats;
    public List<GameObject> plats;

    public int platPosY;
    public int addY;
    public Vector3 platPos;

    public int animOneDel = 4;

    //MUSS SEIN
    //NACHTRAG: NICHTMEHR NÖTIG DA NUN CODE AUF PLAT CONTAINER OBJEKT UND SOMIT IM EDITOR ALS OBJEKT
    //void Awake()
    //{

    //    GM = GameObject.Find("GM");
    //    player = GameObject.Find("Cube");
    //    initCODES();
    //    //triggerCode();
    //}

    // MUSS HIER MANUEL INITIALISIERT WERDEN DA: PREFAB !
    //NACHTRAG: NICHTMEHR NÖTIG DA NUN CODE AUF PLAT CONTAINER OBJEKT UND SOMIT IM EDITOR ALS OBJEKT
    //void initCODES()
    //{
    //    gameConstCODE = GM.GetComponent<gameCONST>();
    //    gameControllerCODE = GM.GetComponent<GameController>();
    //    playerBevCODE = player.GetComponent<playerBev>();
    //}

    // Use this for initialization
    void Start()
    {
        //Animation anim["Plat1anim"].speed = animSpeed;
        //this.GetComponent<Animation>().;
        //animation["Plat1anim"].speed = animSpeed;
        //curPlat = this.gameObject;

        // GENERISCHER TYP BESSER
        //plats = new ArrayList<GameObject>();
        plats = new List<GameObject>();

        //curPlat.gameObject.name = "Platform" + plats.Count;
        //SETS INITIAL POSITION 4 FIRST PLATFORM
        //this.gameObject.transform.position = platPos;

        //ADD THIS PLATFORM
        //plats.Add(curPlat);
    }

    // Update is called once per frame
    void Update()
    {
        //PLATFORM ANIMATIONEN
        //WENN BEI NEUER PLATFORM PLAY AUTOMATICALLY AUS IST
        //ERST AB NÄCHSTER PLATFORM AUSFÜHREN
        if (gameControllerCODE.firstJump == false)
        {
            //WENN AKTUELLE PLATFORM NOCH NICHT ANIMIERT
            if (curPlat.GetComponent<Animation>().playAutomatically == false)
            {
                //REFERENZ AUF UNTERE PLATFORM
                GameObject previousPlat = plats[plats.Count - 1];
                //ABCHECKEN WELCHE ANIMATION
                if (previousPlat.GetComponent<Animation>().clip == previousPlat.GetComponent<Animation>().GetClip("Plat1anim"))
                {
                    //curPlat.animation.Play("Plat1anim", PlayMode.StopAll);
                    //yield return new WaitForSeconds(animOneDel);

                    //ANIMATION VON AKTUELLER PLATFORM STARTEN WENN ...
                    if (previousPlat.transform.position.x > 2.4f)
                    {
                        setAnim(previousPlat);
                    }
                    //4 CHANGE COL BACK
                    else
                    {
                        changeCol(curPlat, previousPlat);

                    }
                    //Destroy(curPlat);
                    //print("WaitAndPrint " + Time.time);
                }
                //WENN ANDERE ANIMATION DANN ...
                else if (previousPlat.GetComponent<Animation>().clip == previousPlat.GetComponent<Animation>().GetClip("Plat2anim"))
                {
                    //curPlat.animation.Play("Plat1anim", PlayMode.StopAll);
                    //yield return new WaitForSeconds(animOneDel);

                    //ANIMATION VON AKTUELLER PLATFORM STARTEN WENN ... (UNTERE PLATFORM NICHT SYNCHRON ALSO GANZ RECHTS ODER GANZ LINKS)
                    if (previousPlat.transform.position.x > 2.4f || previousPlat.transform.position.x < -2.4f)
                    {
                        setAnim(previousPlat);
                    }
                    else
                    {
                        changeCol(curPlat, previousPlat);

                    }
                    //Destroy(curPlat);
                    //print("WaitAndPrint " + Time.time);
                }

                else if (previousPlat.GetComponent<Animation>().clip == previousPlat.GetComponent<Animation>().GetClip("Plat3anim"))
                {
                    //curPlat.animation.Play("Plat1anim", PlayMode.StopAll);
                    //yield return new WaitForSeconds(animOneDel);

                    //ANIMATION VON AKTUELLER PLATFORM STARTEN WENN ...
                    if (previousPlat.transform.position.x > 1.9f || previousPlat.transform.position.x < -1.9f)
                    {
                        setAnim(previousPlat);
                    }
                    else
                    {
                        changeCol(curPlat, previousPlat);

                    }
                    //Destroy(curPlat);
                    //print("WaitAndPrint " + Time.time);
                }

                else if (previousPlat.GetComponent<Animation>().clip == previousPlat.GetComponent<Animation>().GetClip("Plat4anim"))
                {
                    //curPlat.animation.Play("Plat1anim", PlayMode.StopAll);
                    //yield return new WaitForSeconds(animOneDel);

                    //ANIMATION VON AKTUELLER PLATFORM STARTEN WENN ...
                    if (previousPlat.transform.position.x > 3.9f)
                    {
                        setAnim(previousPlat);
                    }
                    else
                    {
                        changeCol(curPlat, previousPlat);
                    }
                    //Destroy(curPlat);
                    //print("WaitAndPrint " + Time.time);
                }
            }

        }

        //FIRST PLATFORM SPAWN
        if (player.GetComponent<playerBev>().grounded == true && gameControllerCODE.firstJump == true)
        {

            gameConstCODE.Log(this.ToString(), debLog, "ERSTE PLATFORM WIRD GESPAWNET");
            //SETS POSITION FOR FIRST PLAT
            //platPosY = 4;
            //NACHTRAG: SET THAT IN INSPECTOR
            platPos = new Vector3(0, platPosY, 0);
            gameControllerCODE.highestP = 0;
            gameControllerCODE.recieveScore = true;
            initPlat();
            gameControllerCODE.firstJump = false;
        }
        //NICHT ERSTE PLATFORM NÄCHSTE ERST SPAWNEN WENN WEITER OBEN
        //ABFRAGE VERHINDERT DAS AUF PLAT ZUGEGRIFFEN WIRD OBWOHL NOCH NICHT INITAILISIERT
        //PASSIERT WENN UPDATE AUSGEFÜHRT WIRD OBWOHL CUBE NOCH NICHT AUF BODEN
        //ALSO VOR DEM ERSTEN SPRUNG BEVOR CUBE AUFGEKOMMEN
        else if (!gameControllerCODE.firstJump == true)
        {
            float playerPos = player.transform.position.y;
            float curPlatPos = curPlat.transform.position.y;
            //WENN SPIELER ÜBER VORHERIGEN PLATFORM
            if (playerPos > curPlatPos)
            {
                //ERST SPAWNEN WENN SPIELER AUF PLATFORM IST UND NICHT SPRINGT
                //UND PLATFORM OBERSTE PLATFORM BERÜHRT
                if (player.GetComponent<playerBev>().grounded == true && curPlat.GetComponent<isTouched>().touched == true)
                {
                    gameConstCODE.Log(this.ToString(), debLog, "NÄCHSTE PLATFORM WIRD GESPAWNET");
                    //SETS POSITION FOR NEXT PLAT
                    //curPlatPos =+ 3;
                    //platPos = new Vector3(0, curPlatPos, 0);
                    platPosY += addY;
                    platPos = new Vector3(0, platPosY, 0);
                    initPlat();
                }
            }
        }
    }

    void setAnim(GameObject previousPlat)
    {

        //CHANGE COLOR TO MAKE VISUAL
        //DOESN`T WORK CORRECTLY
        //previousPlat.GetComponent<Material>().SetColor("_Color", Color.red);
        //previousPlat.GetComponent<Renderer>().material.color = Color.red;

        //ONLY WORKS WHEN LEAGACY SHADERS > VERTEX LIT SELECTED
        //WHATEVER ^^
        //UNITY IS QUITE BUGGY IN 2017
        //BUT WHEN USING THAT THE MAIN COLOR IS CHANGING COLOR NOT THE EMISSION AS IT IS WITHOUT THET "OLD" SHADER
        //NOPE IT MUST BE UNLIT/COLOR !!!
        //previousPlat.GetComponent<Material>().SetColor("_EmissionColor", Color.red);

        //CREATE NEW MAT BECAUSE IT FINDS NO

        //previousPlat.GetComponent<Material>().SetColor("_Color", Color.red);
        //FINNALLY WOOOOOORKS !!!!!!!!!!!!!!!!!
        //ACCESS MATERIAL THROUGH RENDERER !
        previousPlat.GetComponent<Renderer>().material.SetColor("_Color", Color.red);
        //Debug.Log(previousPlat.GetComponent<Material>().ToString());
        //Debug.Log(previousPlat.name);

        //previousPlat.GetComponent<Renderer>().material.color = Color.red;

        curPlat.GetComponent<Animation>().playAutomatically = true;
        gameConstCODE.Log(this.ToString(), debLog, "Animation nach " + (Time.time - animOneDel) + "begonnen");
    }

    void changeCol(GameObject curPlat, GameObject prevPlat)
    {
        curPlat.GetComponent<Renderer>().material.SetColor("_Color", Color.red);
        Debug.Log("Color changed to red");
        //WENN VORHERIGE PLATFORM EXISTIERT
        if (prevPlat != null)
        {
            prevPlat.GetComponent<Renderer>().material.SetColor("_Color", Color.black);
            Debug.Log("Color resettet");
        }

    }

    void initPlat()
    {
        gameConstCODE.Log(this.ToString(), debLog, "PLATFORM WURDE GESPAWNET");
        //WEISE PLAFTROM ZU UND INSTANZIIERE
        curPlat = Instantiate<GameObject>(platPref);

        //FUNKTIONIERT NICHT DA ANIMATION ALLE ACHSEN ANIMIERT
        //gameConstCODE.Log(this.ToString(), deb, "SET POSITION, platPos is: "+ platPos);
        //curPlat.transform.position = platPos;

        //ERSTELLE PARENT CONTAINER (FÜR JEDE EINZELNE PLATFORM) UM DIESE DYNAMISCH ZU POSITIONIEREN
        GameObject con = new GameObject();
        con.name = "" + (plats.Count + 1);
        //SET CONTAINER (OF PLATFORM) AS KIND OF CONTAINER (FOR ALL)
        con.transform.SetParent(this.gameObject.transform, true);


        gameConstCODE.Log(this.ToString(), debLog, "POSITION SET, PLAT TRANS.POS IS: " + curPlat.transform.position);
        curPlat.name = "Platform" + (plats.Count + 1);

        //SETZE CONTAINER ALS PARENT FÜR PLATFORM
        curPlat.transform.SetParent(con.transform, true);
        //WENN NICHT ERSTE PLATFROM
        //ÄNDERE ANIMATION
        if (plats.Count != 0)
        {
            curPlat.GetComponent<Animation>().playAutomatically = false;
            //StartCoroutine("delayAnimStart");
        }

        //DEFINIERE POSITION 
        //MUSS SO ANGEWAND WERDEN DA ANIMATION ACHSEN DER PLATFORM BEEINFLUSST
        con.transform.position = platPos;
        plats.Add(curPlat);
    }

    //AUSKOMMENTIERT DA ICH NUN NACH DER POSITION DER PLATFORMEN GEHE
    //UNC NICHT WIE HIER EIN GEWISSE ZEIT WARTE
    //private IEnumerator delayAnimStart()
    //{
    //    while (true)
    //    {
    //        //WENN ANIMATION ... DANN WARTE SO UND SO LANGE
    //    //BZW. SPIELE ERST AB ERST WENN AN EINER GEWISSEN POS
    //        //WENN ANIMATIONSCLIP ANIM 1 IST
    //        if(curPlat.GetComponent<Animation>().clip == curPlat.GetComponent<Animation>().GetClip("Plat1anim"))
    //        {
    //            //curPlat.animation.Play("Plat1anim", PlayMode.StopAll);
    //        yield return new WaitForSeconds(animOneDel);
    //        curPlat.GetComponent<Animation>().playAutomatically = true;
    //        gameConstCODE.Log(this.ToString(), deb, "Animation nach " + (Time.time - animOneDel) + "begonnen");
    //        //Destroy(curPlat);
    //        //print("WaitAndPrint " + Time.time);
    //        }


    //        }
    //    }
    //}
}
