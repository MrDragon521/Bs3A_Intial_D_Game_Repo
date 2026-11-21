using UnityEngine;

[CreateAssetMenu(fileName = "HealthInfo", menuName = "Scriptable Objects/HealthInfo")]
public class HealthInfo : ScriptableObject
{
    public HealthEvents events;
    public int startHealth;
    public int maxHealth;
}
