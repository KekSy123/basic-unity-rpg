using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

[RequireComponent(typeof(CapsuleCollider))]
[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(NavMeshAgent))]

public class EnemyBehavior : MonoBehaviour
{
    [Header("Health & Mana")]
    public int enemyMaxHealth = 100;
    public int enemyCurHealth { get; private set; }
    public Slider enemyHealthSlider;
    public GameObject EnemyHealthCanvas;
    private PlayerTakeDamage playerTakeDamage;

    public int damage;
    public GameObject PlayerPrefab;

    // Nav mesh agent
    private NavMeshAgent navMeshAgent;
    private Animator anim;
    private bool walking;

    // Radius 
    public float lookRadius;
    public float attackRadius;

    // Attack
    private float nextAttack;
    public float attackRate = 1f;

    // Target
    Transform targetPlayer;
    public GameObject levelUpSystem;

    void Start()
    {
        anim = GetComponentInChildren<Animator>();
        navMeshAgent = GetComponent<NavMeshAgent>();
        targetPlayer = PlayerManager.instance.ourPlayer.transform;
        playerTakeDamage = targetPlayer.GetComponent<PlayerTakeDamage>();
    }

    // Update is called once per frame
    void Update()
    {
        anim.SetBool("walking", walking);

        if (!walking)
        {
            anim.SetBool("idling", true);
        }
        else
        {
            anim.SetBool("idling", false);
        }

        float distance = Vector3.Distance(transform.position, targetPlayer.position);
        if (distance <= lookRadius && playerTakeDamage.isDead == false)
        {
            //move to the player
            MoveAndAttack();
        }
       else
        {
            walking = false;
        }
        // update walking
        float time = 5 - Time.time;
        if (Input.GetKeyDown(KeyCode.T))
        {
            TakeDamage(100);
        }
    }
    void Awake()
    {
        enemyCurHealth = enemyMaxHealth;
    }

    void MoveAndAttack()
        {
            navMeshAgent.destination = targetPlayer.position;

            if(!navMeshAgent.pathPending && navMeshAgent.remainingDistance > attackRadius )
            {
            // move closer
                navMeshAgent.isStopped = false;
                walking = true;
            }
            else if (!navMeshAgent.pathPending && navMeshAgent.remainingDistance <= attackRadius)
            {
            //attack
            anim.SetBool("fighting", false);
            transform.LookAt(targetPlayer);
            
            if(Time.time > nextAttack)
            {
                nextAttack = Time.time + attackRate;

                anim.SetBool("fighting", true);
            }

             navMeshAgent.isStopped = true;
             walking = false;
            }            
        }


    public void TakeDamage(int damage)
    {
        enemyCurHealth -= damage;
        enemyHealthSlider.maxValue = enemyMaxHealth;
        enemyHealthSlider.value = enemyCurHealth;
        Debug.Log("takes " + damage + " damage.");

        if (enemyCurHealth <= 0)
        {
            Debug.Log("Enemy has 0 health");
            anim.SetBool("isKilled", true);
            Destroy(this);
            levelUpSystem.GetComponent<LevelUpSystem>().AddXP();
           
        }
    }

    // Check if player collides with enemy sword, if so then player takes damage.
    public float damageCooldown = 0.5f;
    private float nextDamageTime = 0f;

    private void OnTriggerEnter(Collider other)
    {
        if (Time.time < nextDamageTime) return;

        if (other.CompareTag("PlayerWeapon"))
        {
            if (playerTakeDamage != null)
            {
                TakeDamage(playerTakeDamage.damage);
                Debug.Log("hit");
                nextDamageTime = Time.time + damageCooldown;
            }
        }
    }

    void OnDrawGizmos()
    {
        UnityEditor.Handles.color = Color.yellow;
        UnityEditor.Handles.DrawWireArc(transform.position + new Vector3(0, 0.2f, 0), transform.up, transform.right, 360, lookRadius);

        UnityEditor.Handles.color = Color.red;
        UnityEditor.Handles.DrawWireArc(transform.position + new Vector3(0, 0.2f, 0), transform.up, transform.right, 360, attackRadius);

    }    
}

