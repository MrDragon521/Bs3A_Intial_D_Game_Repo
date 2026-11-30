using System.Diagnostics;
using UnityEngine;
using UnityEngine.InputSystem;
using static GameManager;
public class StateManager : MonoBehaviour
{
    public GameManager gameManager;
    private PlayerInput input;

    private void Awake()
    {
        input = GetComponent<PlayerInput>();
    }

    private void OnEnable()
    {
        gameManager.events.OnPackingState += PackingState;
        gameManager.events.OnDrivingState += DrivingState;
        gameManager.events.OnDeadState += DeadState; 
        gameManager.events.OnPaymentState += PaymentState;
    }
    private void OnDisable()
    {
        gameManager.events.OnPackingState -= PackingState;
        gameManager.events.OnDrivingState -= DrivingState;
        gameManager.events.OnDeadState -= DeadState; 
        gameManager.events.OnPaymentState -= PaymentState;
    }

    protected virtual void PackingState()
    {

    }

    protected virtual void DrivingState()
    {

    }

    protected virtual void DeadState()
    {

    }

    protected virtual void PaymentState()
    {

    }

    protected void SetUI(GameObject[] ui, bool isEnabled)
    {
        for(int i = 0; i < ui.Length; i++)
        {
            ui[i].SetActive(isEnabled);
        }
    }

    protected void SetComponent(MonoBehaviour[] component, bool isEnabled)
    {
        for (int i = 0; i < component.Length; i++)
        {
            component[i].enabled = isEnabled;
        }
    }

    protected void SetController(string nMapping)
    {
        input.SwitchCurrentActionMap(nMapping);
    }
}
