using UnityEngine;
using UnityEngine.UI;

public class HealthUI : MonoBehaviour
{
    [SerializeField] private Slider healthBar;
    [SerializeField] private int maxHealth = 5;

    void Start()
    {
        healthBar.maxValue = maxHealth;
        healthBar.value = maxHealth;
    }

    void OnEnable()
    {
        GameEvents.OnPlayerDamaged += UpdateHealth;
    }

    void OnDisable()
    {
        GameEvents.OnPlayerDamaged -= UpdateHealth;
    }

    void UpdateHealth(int currentHealth)
    {
        healthBar.value = currentHealth;
    }
}