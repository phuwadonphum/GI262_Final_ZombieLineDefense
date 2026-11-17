using UnityEngine;

public class Zombie : MonoBehaviour
{
    public int health = 2;
    public float speed = 2.5f;
    public int attackDamage = 1;
    public float chaseRange = 5f;
    public float attackCooldown = 1f;

    private Transform player;
    private float nextAttackTime;

    void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
        }
    }

    void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.isGameOver) return;

        if (player != null && Vector3.Distance(transform.position, player.position) <= chaseRange)
        {
            Vector3 direction = (player.position - transform.position).normalized;
            direction.y = 0;
            transform.position += direction * speed * Time.deltaTime;
        }
        else
        {
            transform.Translate(Vector3.back * speed * Time.deltaTime, Space.World);
        }
    }

    public void TakeDamage(int amount)
    {
        health -= amount;
        if (health <= 0)
        {
            Die(true);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.name == "DefenseWall")
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnZombieBreached();
            }
            Die(false);
        }
    }

    void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player") && Time.time >= nextAttackTime)
        {
            PlayerController pc = other.GetComponent<PlayerController>();
            if (pc != null)
            {
                pc.TakeDamage(attackDamage);
                nextAttackTime = Time.time + attackCooldown;
            }
        }
    }

    void Die(bool killedByPlayer)
    {
        if (WaveManager.Instance != null)
        {
            WaveManager.Instance.OnZombieRemoved();
        }
        Destroy(gameObject);
    }
}

