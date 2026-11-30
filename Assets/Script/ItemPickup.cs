using UnityEngine;

public enum ItemType
{
    Heal,
    WallRepair
}

public class ItemPickup : MonoBehaviour
{
    public ItemType itemType = ItemType.Heal;
    public int value = 10;
    public float rotateSpeed = 90f;

    void Update()
    {
        transform.Rotate(Vector3.up * rotateSpeed * Time.deltaTime);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            ApplyEffect(other.gameObject);
            Destroy(gameObject);
        }
    }

    public void ApplyEffect(GameObject playerObj)
    {
        if (itemType == ItemType.Heal)
        {
            PlayerController pc = playerObj.GetComponent<PlayerController>();
            if (pc != null)
            {
                pc.Heal(value);
            }
        }
        else if (itemType == ItemType.WallRepair)
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.RepairDefense(value);
            }
        }
    }
}

