using UnityEngine;

public class CarFollowCam : MonoBehaviour
{
    public Transform focusPoint;
    public Transform trackPos;

    public float smoothness = 10f;

    public float angleHeight;

    private Vector3 targetPos;
    public float distance;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    void Update()
    {

    }

    // Update is called once per frame
    void FixedUpdate()
    {
        //FollowCar();
        distance = Vector3.Distance(transform.position, trackPos.position * smoothness);

        //distance = Mathf.Pow(Vector3.Distance(transform.position, targetPos), smoothness);

        transform.position = Vector3.Lerp(transform.position, trackPos.position, distance * Time.deltaTime);



        transform.LookAt(new Vector3(focusPoint.transform.position.x, focusPoint.transform.position.y + angleHeight, focusPoint.transform.position.z));
    }

    private void FollowCar()
    {
        float d = Vector3.Distance(transform.position, trackPos.position);
        transform.position = trackPos.forward * d;
    }
}
