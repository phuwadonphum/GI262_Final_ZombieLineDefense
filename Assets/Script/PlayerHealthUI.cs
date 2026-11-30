using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthUI : MonoBehaviour
{
    public Slider healthSlider;
    public PlayerController player;
    private Quaternion fixedRotation;

    void Start()
    {
        fixedRotation = transform.rotation;
        if (player != null && healthSlider != null)
        {
            healthSlider.maxValue = player.maxHealth;
            healthSlider.value = player.currentHealth;
        }
    }

    void LateUpdate()
    {
        transform.rotation = fixedRotation;
        if (player != null && healthSlider != null)
        {
            healthSlider.value = player.currentHealth;
        }
    }
}

