using UnityEditor.PackageManager;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI;

public class Health : HealthManager
{

    protected int curHealth;
    public int maxHealth = 1;

    void OnEnable()
    {
        curHealth = maxHealth;

        events.OnDamageEvent += Damage;
        events.OnHealEvent += Heal;
    }

    public void Damage(int dmg)
    {
        curHealth -= dmg;
        UpdateHealth();
        CheckHealth();
    }

    public void Heal(int heal)
    {
        curHealth += heal;

        if (curHealth > maxHealth)
        {
            curHealth = maxHealth;
        }
    }

    private void CheckHealth()
    {
        if (curHealth <= 0)
        {
            events.OnDeathEvent?.Invoke();
        }

    }

    private void UpdateHealth()
    {
        Debug.Log("Health = " + curHealth);
    }
}
//events.OnMoveInput += SetInputDir;
//player.ID.events.OnMoveInput?.Invoke(value.Get<Vector2>());