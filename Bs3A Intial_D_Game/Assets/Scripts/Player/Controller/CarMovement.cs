using UnityEngine;
using System;
using System.Collections.Generic;

public class CarMovement : SystemManager
{
    public enum Axel
    {
        Front,
        Reer
    }

    [Serializable]
    public struct Wheel
    {
        public GameObject wheelModel;
        public WheelCollider wheelCollider;
        public Axel axel;
    }

    public float fwdAcc = 60f;
    public float revAcc = 40f;
    public float accerleration;

    public float maxAccerleration = 200f;

    public float brakeForce = 100f;

    public float speed;

    public float turnSens = 1f;
    public float maxSteerAngle = 30f;

    public List<Wheel> wheels;

    private float accerlerationInput;
    private float steerInput;



    private Rigidbody rb;

    protected override void Awake()
    {
        base.Awake();
        rb = GetComponentInChildren<Rigidbody>();
    }

    private void OnEnable()
    {
        player.ID.events.OnThrottleInput += Throttle;
        player.ID.events.OnSteerInput += Turn;
        player.ID.events.OnBrakeInput += Brake;
    }

    void FixedUpdate()
    {
        Accerlerate();
        Drive();
        Steer();
        RotImpulse();

        //Test();
    }

    private void Update()
    {
        currentSpeed();
    }

    private void Throttle(float dir)
    {
        accerlerationInput = dir;
    }

    private void Turn(float dir)
    {
        steerInput = dir;
    }

    private void currentSpeed()
    {
        speed = rb.linearVelocity.magnitude;
    }

    private float Accerlerate()
    {
        accerleration = accerlerationInput > 0f ? fwdAcc : revAcc;
        return Mathf.Lerp(rb.linearVelocity.magnitude, maxAccerleration, accerleration);
    }
    private void Drive()
    {
        foreach(var wheel in wheels)
        {
            if (wheel.axel == Axel.Reer)
            {
                wheel.wheelCollider.motorTorque = accerlerationInput * Accerlerate() * maxAccerleration * Time.deltaTime;
            }
        }
    }

    private void Steer()
    {
        foreach(var wheel in wheels)
        {
            if (wheel.axel == Axel.Front)
            {
                var _steerAngle = steerInput * turnSens * maxSteerAngle;
                wheel.wheelCollider.steerAngle = Mathf.Lerp(wheel.wheelCollider.steerAngle, _steerAngle, 0.6f);
            }
        }
    }

    private void Brake(float active)
    {
        foreach (var wheel in wheels)
        {
            wheel.wheelCollider.brakeTorque = 300 * brakeForce * Time.deltaTime * active;
        }
    }

    private void RotImpulse()
    {
        Vector3 impDir = transform.right * steerInput * 0.2f * accerlerationInput;
        rb.AddForce(impDir, ForceMode.VelocityChange);
    }
}
