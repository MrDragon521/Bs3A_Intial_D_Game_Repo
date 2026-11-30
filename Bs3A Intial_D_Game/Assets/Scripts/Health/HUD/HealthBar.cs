using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HealthBar : MonoBehaviour
{
    [SerializeField] Health health;
    private Slider healthBar;
    private TextMeshProUGUI healthBarText;

    private int maxHealth;
    private int currentHealth;


    private void Awake()
    {
        healthBar = GetComponent<Slider>();
        healthBarText = GetComponentInChildren<TextMeshProUGUI>();
    }

    private void OnEnable()
    {
        health.ID.events.OnSetHealthBar += SetHealthBar;
        health.ID.events.OnSetMaxHealthBar += SetMaxHealth;
    }
    
    private void SetMaxHealth(int mHealth)
    {
        maxHealth = mHealth;
        healthBar.maxValue = mHealth;
    }

    private void SetHealthBar(int sHealth)
    {
        currentHealth = sHealth;

        healthBarText.text = currentHealth.ToString() + "/" + maxHealth.ToString();
        healthBar.value = sHealth;
    }
}
