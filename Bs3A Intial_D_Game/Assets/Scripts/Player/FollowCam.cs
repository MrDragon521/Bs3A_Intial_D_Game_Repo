using Unity.VisualScripting;
using UnityEngine;

public class FollowCam : MonoBehaviour
{
    public float smoothness = 5.0f;
    public float angleHeight = 1f;
    public float fowardDis;

    public float distance;
    public Transform target;

    public GameObject focusPoint;
    public Vector2 targetPos;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        CameraPos();
        FocusRot();
    }

    private void CameraPos()
    {
        targetPos = target.position - (target.forward * transform.position.x) + (target.up * transform.position.y);

        transform.position = Vector3.Lerp(transform.position, target.position, smoothness * Time.deltaTime);

        //distance = Mathf.Pow(Vector3.Distance(transform.position, targetPos), fowardDis);
        //transform.position = Vector3.MoveTowards(transform.position, targetPos, distance * Time.deltaTime);
    }

    private void FocusRot()
    {
        //transform.GetChild(0).transform.localRotation = Quaternion.Lerp(transform.GetChild(0).transform.localRotation, 0f, 5 * Time.deltaTime);

        transform.LookAt(new Vector3(focusPoint.transform.position.x, focusPoint.transform.position.y + angleHeight, focusPoint.transform.position.z));
    }
}
