using UnityEngine;

public class ArcadeCarMovement : SystemManager
{

    public float maxSpeed = 60f;
    public float revSpeed = 40f;

    public float turnSens = 1f;

    private float speed;
    public Rigidbody rb;

    //protected override void Awake()
    //{
    //    base.Awake();
    //    //rb = GetComponent<Rigidbody>();
    //}

    private void OnEnable()
    {
        player.ID.events.OnThrottleInput += Throttle;
        player.ID.events.OnSteerInput += Steer;
        //player.ID.events.OnBreakInput +=
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb.transform.parent = null;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        Accelerate();
    }

    void Update()
    {
        transform.position = rb.transform.position;
    }

    private void Throttle(float dir)
    { 
        //speed = maxSpeed * dir;
        speed = dir > 0 ? dir * maxSpeed : dir * revSpeed;
    }

    private void Accelerate()
    {
        rb.AddForce(transform.forward * speed, ForceMode.Acceleration);
    }

    private void Steer(float dir)
    {
        rb.transform.Rotate(Vector3.up * dir * turnSens, Space.Self);
        Debug.Log("no worky");
    }
}
