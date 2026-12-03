using UnityEngine;

public class UIStateManager : StateManager
{
    public GameObject[] packingUI;
    public GameObject[] drivingUI;
    public GameObject[] deadUI;
    public GameObject[] paymentUI;

    protected override void PackingState()
    {
        SetUI(packingUI, true);
        SetUI(drivingUI, false);
        SetUI(paymentUI, false);
    }

    protected override void DrivingState()
    {
        SetUI(drivingUI, true);
        SetUI(packingUI, false);
    }

    protected override void DeadState()
    {
        SetUI(deadUI, true);
        SetUI(drivingUI, false);
    }

    protected override void PaymentState()
    {
        SetUI(paymentUI, true);
        SetUI(drivingUI, false);
    }
}
