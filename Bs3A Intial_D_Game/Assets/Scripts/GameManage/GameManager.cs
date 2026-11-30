using UnityEngine;
using System;

public class GameManager : MonoBehaviour
{

    public GameStateEnum currentState = GameStateEnum.Packing;
    public ManagerEvents events;

    private void OnEnable()
    {
        events.OnSetState += SetGameState;
    }

    private void Start()
    {
        SetGameState(GameStateEnum.Packing);
    }

    private void SetGameState(GameStateEnum newState)
    {
        currentState = newState;
        switch (currentState)
        {
            case GameStateEnum.Packing:
                Debug.Log("GM - State = Packing");
                events.OnPackingState.Invoke();
                break;
            case GameStateEnum.Driving:
                Debug.Log("GM - State = Driving");
                events.OnDrivingState.Invoke();
                break;
            case GameStateEnum.Dead:
                Debug.Log("GM - State = Dead");
                events.OnDeadState.Invoke();
                break;
            case GameStateEnum.Payment:
                Debug.Log("GM - State = Payment");
                events.OnPaymentState.Invoke();
                break;
        }
    }


}
