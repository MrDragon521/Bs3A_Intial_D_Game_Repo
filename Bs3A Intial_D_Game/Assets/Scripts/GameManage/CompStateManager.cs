using UnityEngine;

public class CompStateManager : StateManager
{

    public MonoBehaviour[] packingComponents;
    public MonoBehaviour[] drivingComponents;
    public MonoBehaviour[] deadComponents;
    public MonoBehaviour[] paymentComponents;

    public string packingMapping = "Inventory";
    public string drivingMapping = "Car";

    protected override void PackingState()
    {
        Debug.Log("worky");
        SetComponent(packingComponents, true);
        SetComponent(paymentComponents, false);
        SetController(packingMapping);
    }

    protected override void DrivingState()
    {
        SetComponent(drivingComponents, true);
        SetComponent(packingComponents, false);
        SetController(drivingMapping);
    }

    protected override void DeadState()
    {
        SetComponent(deadComponents, true);
        SetComponent(drivingComponents, false);
    }

    protected override void PaymentState()
    {
        SetComponent(paymentComponents, true);
        SetComponent(drivingComponents, false);
    }
}
