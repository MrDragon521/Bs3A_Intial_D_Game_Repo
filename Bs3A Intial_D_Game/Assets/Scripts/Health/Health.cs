using UnityEngine;

public class Health : MonoBehaviour
{
    public HealthInfo ID;
    private int currentHealth;

    private void Awake()
    {
        currentHealth = ID.startHealth;
    }

    private void OnEnable()
    {
        ID.events.OnDamage += Damage;
    }

    private void OnDisable()
    {
        ID.events.OnDamage -= Damage;
    }

    private void Start()
    {
        ID.events.OnSetMaxHealthBar?.Invoke(ID.maxHealth);
        ID.events.OnSetHealthBar?.Invoke(currentHealth);
    }

    private void Damage(int dmg)
    {
        currentHealth -= dmg;
        CheckHealth(currentHealth);
        ID.events.OnSetHealthBar?.Invoke(currentHealth);
    }

    private void CheckHealth(int health)
    {
        Debug.Log("Current Health = " + currentHealth);
        if (health <= 0)
        {
            Debug.Log("DEAD!");
            ID.events.OnDeath?.Invoke();
        }
    }
}
