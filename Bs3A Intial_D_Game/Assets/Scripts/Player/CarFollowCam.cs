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
        distance = Vector3.Distance(transform.position, trackPos.position * smoothness);

        transform.position = Vector3.Lerp(transform.position, trackPos.position, (distance) * Time.deltaTime);
        transform.LookAt(new Vector3(focusPoint.transform.position.x, focusPoint.transform.position.y + angleHeight, focusPoint.transform.position.z));
    }


    private void FollowCar()
    {
        float d = Vector3.Distance(transform.position, trackPos.position);
        transform.position = trackPos.forward * d;
    }
}
