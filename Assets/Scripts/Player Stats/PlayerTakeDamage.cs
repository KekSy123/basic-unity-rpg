using UnityEngine;
using UnityEngine.UI;

public class PlayerTakeDamage : MonoBehaviour
{
    [Header("Health")]
    public int max_health = 100;
    public int cur_health { get; private set; }

    public bool isDead { get; private set; }

    public GameOverScreenManager manager;
    public GameObject healthBarCanvas;
    public Slider healthBar;

    public int damage;
    private Animator anim;
    private Rigidbody rb;
    private UnityEngine.AI.NavMeshAgent agent;

    public float damageCooldown = 1f;
    private float nextDamageTime = 0f;

    void Awake()
    {
        cur_health = max_health;
        rb = GetComponent<Rigidbody>();
        agent = GetComponent<UnityEngine.AI.NavMeshAgent>();
    }

    void Start()
    {
        anim = GetComponent<Animator>();
        isDead = false;
    }

    public void TakeDamage(int dmg)
    {
        if (isDead) return; 

        cur_health -= dmg;

        if (healthBar != null)
        {
            healthBar.maxValue = max_health;
            healthBar.value = cur_health;
        }

        Debug.Log($"Player takes {dmg} damage. Current health: {cur_health}");

        if (cur_health <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        isDead = true;
        Debug.Log("Player died");
        anim.SetBool("isAlive", false);
        anim.Play("Death");

        if (agent != null)
            agent.enabled = false;

        MonoBehaviour[] scripts = GetComponents<MonoBehaviour>();
        foreach (var script in scripts)
        {
            if (script is PlayerTakeDamage || script is Animator)
                continue;

            script.enabled = false;
        }

        if (healthBarCanvas != null)
            healthBarCanvas.SetActive(false);

        manager.GameOver();
    }


    private void OnTriggerEnter(Collider other)
    {
        if (isDead) return;
        if (Time.time < nextDamageTime) return;

        if (other.CompareTag("EnemySword") ||
            other.CompareTag("EnemySword2") ||
            other.CompareTag("EnemySword3") ||
            other.CompareTag("Boss"))
        {
            EnemyBehavior enemy = other.GetComponentInParent<EnemyBehavior>();
            if (enemy != null)
            {
                TakeDamage(enemy.damage);
                nextDamageTime = Time.time + damageCooldown;
            }
        }
    }
}
