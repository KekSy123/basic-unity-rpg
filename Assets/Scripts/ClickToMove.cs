using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class ClickToMove : MonoBehaviour
{

    [Header("Stats")]
    public float attackDistance;
    public float attackRate;
    private float nextAttack;

    //ENEMY
    private Transform targetedEnemy;
    private bool enemyClicked;
    private bool walking;

    //ABILITIES 
   [Header("Abilities settings")]
     public Texture2D ab1;
     public Texture2D ab1CD;
     float ab1Timer = 0;
     public float ab1CDTime;
    //------------------------------/
     public Texture2D ab2;
     public Texture2D ab2CD;
     float ab2Timer = 0;
     public float ab2CDTime;
     //------------------------------/
     public Texture2D ab3;
     public Texture2D ab3CD;
     float ab3Timer = 0;
     public float ab3CDTime;
     //------------------------------/
     public Texture2D ab4;
     public Texture2D ab4CD;
     float ab4Timer = 0;
     public float ab4CDTime;

    // Abilities Coordinates and sizes
    public int osX;
    public int osY;
    public int sizeX = 50;
    public int sizeY = 50;
    

    //OBJECTS
    private Transform clickedObject;
    private bool objectClicked;

    //NAV MESH AGENT
    private NavMeshAgent navMeshAgent;
    private Animator anim;
  

    //DOUBLE CLICK
    private bool oneClick;
    private bool doubleClick;
    private float timerForDoubleClick;
    private float delay = 0.25f;

    void Awake()
    {
        anim = GetComponent<Animator>();
        navMeshAgent = GetComponent<NavMeshAgent>();
    }

    // Update is called once per frame
    void Update()
    {
        //Abilities time delta time
        ab1Timer -= Time.deltaTime;
        ab2Timer -= Time.deltaTime;
        ab3Timer -= Time.deltaTime;
        ab4Timer -= Time.deltaTime; 

        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        CheckDoubleClick();

        if (Input.GetButtonDown("Fire2"))
        {
            navMeshAgent.ResetPath();
            if (Physics.Raycast(ray, out hit, 1000))
            {
                if (hit.collider.tag == "Enemy")
                {
                    targetedEnemy = hit.transform;
                    enemyClicked = true;

                }
                else if (hit.collider.tag == "Chest")
                {
                    objectClicked = true;
                    clickedObject = hit.transform;
                }
                else if (hit.collider.tag == "Item")
                {
                    objectClicked = true;
                    clickedObject = hit.transform;
                }
                else if (hit.collider.tag == "Info")
                {
                    objectClicked = true;
                    clickedObject = hit.transform;
                }
                else
                {
                    walking = true;
                    enemyClicked = false;
                    navMeshAgent.isStopped = false;
                    navMeshAgent.destination = hit.point;
                }
            }
        }
        if (enemyClicked && doubleClick)
        {
            MoveAndAttack();
        }
        else if (enemyClicked)
        {
            //select enemy          
        }
        else if (objectClicked && clickedObject.gameObject.tag == "Item")
        {

        }
        else if (objectClicked && clickedObject.gameObject.tag == "Info")
        {
            ReadInfos(clickedObject);
        }
        else if (objectClicked && clickedObject.gameObject.tag == "Chest")
        {
            OpenChest(clickedObject);
        }
        else
        {
            if (!navMeshAgent.pathPending && navMeshAgent.remainingDistance <= navMeshAgent.stoppingDistance)
            {
                walking = false;
            }
            else if (!navMeshAgent.pathPending && navMeshAgent.remainingDistance >= navMeshAgent.stoppingDistance)
            {
                walking = true;
            }
        }

        anim.SetBool("isWalking", walking);

        if (Input.GetKey(KeyCode.LeftShift))
        {
            navMeshAgent.speed = 7f;
            anim.SetBool("isRunning", walking);
            anim.SetBool("isWalking", false);
        }
        else
        {
            navMeshAgent.speed = 3.5f;
            anim.SetBool("isRunning", false);
            anim.SetBool("isWalking", walking);
        }

        if (!walking)
        {
            anim.SetBool("isIdling", true);
        }
        else
        {
            anim.SetBool("isIdling", false);
        }

    }

    void MoveAndAttack()
    {
        if (targetedEnemy == null)
        {
            return;
        }

        navMeshAgent.destination = targetedEnemy.position;

        if (!navMeshAgent.pathPending && navMeshAgent.remainingDistance > attackDistance)
        {
            navMeshAgent.isStopped = false;
            walking = true;

        }
        else if (!navMeshAgent.pathPending && navMeshAgent.remainingDistance <= attackDistance)
        {
            anim.SetBool("isAttacking", false);
            transform.LookAt(targetedEnemy);
            Vector3 dirToAttack = targetedEnemy.transform.position - transform.position;

            if (Time.time > nextAttack)
            {


                nextAttack = Time.time + attackRate;
                anim.SetBool("isAttacking", true);
            }
            navMeshAgent.isStopped = true;
            walking = false;

        }

    }

    void ReadInfos(Transform target)
    {
        //Set target
        navMeshAgent.destination = target.position;
        //Go close
        if (!navMeshAgent.pathPending && navMeshAgent.remainingDistance > attackDistance)
        {
            navMeshAgent.isStopped = false;
            walking = true;
        }
        //then read
        else if (!navMeshAgent.pathPending && navMeshAgent.remainingDistance <= attackDistance)
        {

            navMeshAgent.isStopped = true;
            transform.LookAt(target);
            walking = false;

            //Print an info
            print(target.GetComponent<Infos>().info);

            objectClicked = false;
            navMeshAgent.ResetPath();
        }
    }

    void OpenChest(Transform target)
    {
        //Set target
        navMeshAgent.destination = target.position;
        //Go close
        if (!navMeshAgent.pathPending && navMeshAgent.remainingDistance > attackDistance)
        {
            navMeshAgent.isStopped = false;
            walking = true;
        }
        //then read
        else if (!navMeshAgent.pathPending && navMeshAgent.remainingDistance <= attackDistance)
        {

            navMeshAgent.isStopped = true;
            transform.LookAt(target);
            walking = false;

            // play animation
            target.gameObject.GetComponentInChildren<Animator>().SetTrigger("Play");


            objectClicked = false;
            navMeshAgent.ResetPath();
        }
    }

    void CheckDoubleClick()
    {
        if (Input.GetButtonDown("Fire2"))
        {
            if (!oneClick)
            {
                oneClick = true;
                timerForDoubleClick = Time.time;
            }
            else
            {
                oneClick = false;
                doubleClick = true;
            }
        }

        if (oneClick)
        {
            if ((Time.time - timerForDoubleClick) > delay)
            {
                oneClick = false;
                doubleClick = false;
            }
        }
    }

    private void OnGUI()
    {
        // Bottom left corner calculation
        int startX = 10;                                    // padding from left
        int startY = Screen.height - sizeY - 10;            // 10 pixels padding from bottom
        int spacing = sizeX + 10;                           // horizontal spacing between abilities

        // Ability 1
        if (ab1Timer <= 0)
        {
            GUI.Label(new Rect(startX + spacing * 0, startY, sizeX, sizeY), ab1);
            if (Input.GetKey(KeyCode.Alpha1))
            {
                AbilityOne();
                anim.SetLayerWeight(1, 1f);
                anim.SetTrigger("isCastingAbilities1");
                Debug.Log("Ability 1 casted");
            }
        }
        else
        {
            GUI.Label(new Rect(startX + spacing * 0, startY, sizeX, sizeY), ab1CD);
        }

        // Ability 2
        if (ab2Timer <= 0)
        {
            GUI.Label(new Rect(startX + spacing * 1, startY, sizeX, sizeY), ab2);
            if (Input.GetKey(KeyCode.Alpha2))
            {
                AbilityTwo();
                anim.SetLayerWeight(1, 1f);
                anim.SetTrigger("isCastingAbilities2");
                Debug.Log("Ability 2 casted");
            }
        }
        else
        {
            GUI.Label(new Rect(startX + spacing * 1, startY, sizeX, sizeY), ab2CD);
        }

        // Ability 3
        if (ab3Timer <= 0)
        {
            GUI.Label(new Rect(startX + spacing * 2, startY, sizeX, sizeY), ab3);
            if (Input.GetKey(KeyCode.Alpha3))
            {
                AbilityThree();
                anim.SetLayerWeight(1, 1f);
                anim.SetTrigger("isCastingAbilities3");
                Debug.Log("Ability 3 casted");
            }
        }
        else
        {
            GUI.Label(new Rect(startX + spacing * 2, startY, sizeX, sizeY), ab3CD);
        }

        // Ability 4
        if (ab4Timer <= 0)
        {
            GUI.Label(new Rect(startX + spacing * 3, startY, sizeX, sizeY), ab4);
            if (Input.GetKey(KeyCode.Alpha4))
            {
                AbilityFour();
                anim.SetLayerWeight(1, 1f);
                anim.SetTrigger("isCastingAbilities4");
                Debug.Log("Ability 4 casted");
            }
        }
        else
        {
            GUI.Label(new Rect(startX + spacing * 3, startY, sizeX, sizeY), ab4CD);
        }
    }



    void AbilityOne()
    {
        ab1Timer = ab1CDTime;
    }
    void AbilityTwo()
    {
        ab2Timer = ab2CDTime;
    }
    void AbilityThree()
    {
        ab3Timer = ab3CDTime;
    }
    void AbilityFour()
    {
        ab4Timer = ab4CDTime;
    }
    
}

