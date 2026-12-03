using UnityEngine;

public class CarFollowCam : MonoBehaviour
{
    public Transform focusPoint;
    public Transform trackPos;

    public float smoothness = 10f;
    public float angleHeight;

    private Vector3 targetPos;
    private float distance;

    void FixedUpdate()
    {
        FollowCar();
        LookAtCar();
    }

    private void FollowCar()
    {
        distance = Vector3.Distance(transform.position, trackPos.position * smoothness);
        transform.position = Vector3.Lerp(transform.position, trackPos.position, (distance) * Time.deltaTime);
    }

    private void LookAtCar()
    {
        transform.LookAt(new Vector3(focusPoint.transform.position.x, focusPoint.transform.position.y + angleHeight, focusPoint.transform.position.z));
    }
}
