using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public CharacterController controller;
    public float speed = 7f;
    public int maxHealth = 50;
    public int currentHealth;
    public GameObject bulletPrefab;
    public Transform firePoint;
    public Animator anim;

    void Start()
    {
        currentHealth = maxHealth;
    }

    void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.isGameOver) return;

        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");
        Vector3 move = Vector3.right * moveX + Vector3.forward * moveZ;
        controller.Move(move * speed * Time.deltaTime);

        if (anim != null)
        {
            bool moving = (moveX != 0f || moveZ != 0f);
            anim.SetBool("isMoving", moving);
        }

        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        Plane groundPlane = new Plane(Vector3.up, Vector3.zero);
        if (groundPlane.Raycast(ray, out float rayDistance))
        {
            Vector3 targetPoint = ray.GetPoint(rayDistance);
            targetPoint.y = transform.position.y;
            transform.LookAt(targetPoint);
        }

        if (Input.GetButtonDown("Fire1"))
        {
            Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
        }
    }

    public void TakeDamage(int amount)
    {
        currentHealth -= amount;
        if (currentHealth <= 0)
        {
            currentHealth = 0;
            if (GameManager.Instance != null)
            {
                GameManager.Instance.isGameOver = true;
                GameManager.Instance.isWin = false;
            }
        }
    }

    public void Heal(int amount)
    {
        currentHealth += amount;
        if (currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
        }
    }
}





