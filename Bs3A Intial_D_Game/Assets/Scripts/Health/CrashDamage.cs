using UnityEngine;

[RequireComponent(typeof(Health))]
public class CrashDamage : SystemManager
{
    public int damage = 2;

    private Health health;
    //private Collision collision;

    protected override void Awake()
    {
        base.Awake();

        health = transform.root.GetComponent<Health>();
    }

    private void OnCollisionEnter(Collision collider)
    {

        if (health == null) { return; }

        health.ID.events.OnDamage?.Invoke(calcDamage(damage));

    }

    private int calcDamage(int damage)
    {
        return (int)Mathf.Round(player.currentSpeed) * damage / 2;
    }
}