using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HealthBar : MonoBehaviour
{
    [SerializeField] Health health;
    public Slider healthBar;
    public TextMeshProUGUI healthBarText;

    private int maxHealth;
    private int currentHealth;


    private void Awake()
    {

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
