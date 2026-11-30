using UnityEngine;

public class ChangeState : MonoBehaviour
{
    
    public GameManager gameManager;

    public GameStateEnum setState = GameStateEnum.Driving;

    public void SetState()
    {
        Debug.Log("State Changed");
        gameManager.events.OnSetState?.Invoke(setState);
    }
}
