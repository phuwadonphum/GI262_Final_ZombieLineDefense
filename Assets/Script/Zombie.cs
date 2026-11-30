using UnityEngine;

public enum ZombieType
{
    Normal,
    Fast,
    Tank
}

public class Zombie : MonoBehaviour
{
    public ZombieType zombieType = ZombieType.Normal;
    public int health = 2;
    public float speed = 2.5f;
    public int attackDamage = 1;
    public float chaseRange = 5f;
    public float attackCooldown = 1f;

    public float zigZagFrequency = 5f;
    public float zigZagMagnitude = 2f;

    public GameObject[] armorParts;

    public GameObject healItemPrefab;
    public GameObject repairItemPrefab;
    [Range(0f, 1f)] public float dropChance = 0.4f;

    private Transform player;
    private float nextAttackTime;
    private int maxHealth;
    private int currentPartIndex = 0;
    private bool isDead = false;
    private static float lastGlobalBreachTime = -1f;

    void Start()
    {
        maxHealth = health;
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
        }
    }

    void Update()
    {
        if (isDead) return;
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

        if (zombieType == ZombieType.Fast)
        {
            float sway = Mathf.Sin(Time.time * zigZagFrequency) * zigZagMagnitude;
            transform.Translate(Vector3.right * sway * Time.deltaTime, Space.World);
        }
    }

    public void TakeDamage(int amount)
    {
        if (isDead) return;
        health -= amount;

        if (zombieType == ZombieType.Tank)
        {
            CheckArmorDetach();
        }

        if (health <= 0)
        {
            Die(true);
        }
    }

    void CheckArmorDetach()
    {
        if (armorParts == null || armorParts.Length == 0 || maxHealth <= 0) return;
        float healthPercent = Mathf.Clamp01((float)health / maxHealth);
        int expectedLostParts = Mathf.FloorToInt((1f - healthPercent) * armorParts.Length);

        while (currentPartIndex < expectedLostParts && currentPartIndex < armorParts.Length)
        {
            GameObject part = armorParts[currentPartIndex];
            if (part != null)
            {
                part.transform.SetParent(null);
                Rigidbody rb = part.GetComponent<Rigidbody>();
                if (rb == null)
                {
                    rb = part.AddComponent<Rigidbody>();
                }
                rb.AddForce(new Vector3(Random.Range(-2f, 2f), 4f, Random.Range(-2f, 2f)), ForceMode.Impulse);
                Destroy(part, 3f);
            }
            currentPartIndex++;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (isDead) return;

        if (other.gameObject.name == "DefenseWall")
        {
            isDead = true;
            Collider col = GetComponent<Collider>();
            if (col != null) col.enabled = false;

            if (Time.time - lastGlobalBreachTime > 0.2f)
            {
                lastGlobalBreachTime = Time.time;
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.OnZombieBreached();
                }
            }
            Die(false);
        }
    }

    void OnTriggerStay(Collider other)
    {
        if (isDead) return;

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
        isDead = true;
        if (killedByPlayer)
        {
            DropRandomItem();
        }

        if (WaveManager.Instance != null)
        {
            WaveManager.Instance.OnZombieRemoved();
        }
        Destroy(gameObject);
    }

    void DropRandomItem()
    {
        if (Random.value > dropChance) return;

        GameObject itemToSpawn = (Random.value < 0.5f) ? healItemPrefab : repairItemPrefab;
        if (itemToSpawn != null)
        {
            Instantiate(itemToSpawn, transform.position + Vector3.up * 0.5f, Quaternion.identity);
        }
    }
}



