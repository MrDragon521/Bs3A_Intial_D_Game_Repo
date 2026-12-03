using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerInput))]
public class InputController : SystemManager
{
    // Recieve Input from USER

    private void OnThrottle(InputValue value)
    {
        player.ID.events.OnThrottleInput?.Invoke(value.Get<float>());
    }

    private void OnSteer(InputValue value)
    {
        player.ID.events.OnSteerInput?.Invoke(value.Get<float>());
    }

    private void OnBrake(InputValue value)
    {
        player.ID.events.OnBrakeInput?.Invoke(value.Get<float>());
    }

    private void OnDrift(InputValue value)
    {
        player.ID.events.OnDriftInput?.Invoke(value.Get<float>());
    }

    private void OnExit()
    {
        Application.Quit();
        Debug.Log("Exit failed");
    }
}
