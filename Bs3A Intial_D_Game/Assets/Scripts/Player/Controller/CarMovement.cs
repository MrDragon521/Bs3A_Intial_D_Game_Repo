using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static CarMovement;

public class CarMovement : SystemManager
{
    public Wheel[] wheels;
    public float fwdAcc = 60f;
    public float revAcc = 40f;
    private float accerleration;

    public float maxAccerleration = 200f;

    public float brakeForce = 100f;

    public float driftStiffness = 1f;

    private float speed;

    public float turnSens = 1f;
    public float maxSteerAngle = 30f;
    public AnimationCurve steeringCurve;
    private float steeringAngle;

    private float gasInput;
    private float steerInput;

    public Transform backEnd;
    private float isDrift;

    private Rigidbody rb;
    public WheelFrictionCurve fFBase;
    public WheelFrictionCurve sFBase;

    protected override void Awake()
    {
        base.Awake();
        rb = GetComponent<Rigidbody>();

        fFBase = wheels[0].wheelCollider.forwardFriction;
        sFBase = wheels[0].wheelCollider.sidewaysFriction;
    }


    private void OnEnable()
    {
        player.ID.events.OnThrottleInput += Throttle;
        player.ID.events.OnSteerInput += Turn;
        player.ID.events.OnBrakeInput += Brake;
        player.ID.events.OnDriftInput += ToggleGrip;
    }

    private void OnDisable()
    {
        player.ID.events.OnThrottleInput -= Throttle;
        player.ID.events.OnSteerInput -= Turn;
        player.ID.events.OnBrakeInput -= Brake;
        player.ID.events.OnDriftInput -= ToggleGrip;
    }

    private void FixedUpdate()
    {
        Accerlerate();
        Drive();
        Steer();
        RotImpulse();
    }

    private void Update()
    {
        CurrentSpeed();
    }

    // sets the gasInput for the direction of the car
    private void Throttle(float dir)
    {
        gasInput = dir;
    }

    // sets the steerInput for steering
    private void Turn(float dir)
    {
        steerInput = dir;
    }

    // gets the current speed and sets it in the player
    private void CurrentSpeed()
    {
        speed = rb.linearVelocity.magnitude;
        player.currentSpeed = speed;
    }

    // calculates the accerleration
    private float Accerlerate()
    {
        accerleration = gasInput > 0f ? fwdAcc : revAcc;
        return Mathf.Lerp(rb.linearVelocity.magnitude, maxAccerleration, accerleration);
    }

    // calculates the speed for the wheels to rotate at
    private void Drive()
    {
        player.ID.events.OnWheelDrive?.Invoke(gasInput * Accerlerate() * maxAccerleration * Time.deltaTime);
    }

    // calculates the direction to steer in
    private void Steer()
    {
        float _steerAngle = steerInput * steeringCurve.Evaluate(speed);

        _steerAngle += Vector3.SignedAngle(transform.forward * gasInput, rb.linearVelocity + transform.forward * gasInput,Vector3.up);
        _steerAngle = Mathf.Clamp(_steerAngle, -90f, 90f);

        player.ID.events.OnWheelAngle?.Invoke(_steerAngle);
    }

    // toggles the grip of the car
    private void ToggleGrip(float active)
    {
        WheelFrictionCurve fwdFriction = fFBase;
        WheelFrictionCurve sideFriction = sFBase;

        fwdFriction.stiffness = driftStiffness;
        sideFriction.stiffness = driftStiffness;

        if (active == 1f)
        { player.ID.events.OnWheelFriction?.Invoke(sideFriction, fwdFriction); return; }

        else 
        { player.ID.events.OnWheelFriction?.Invoke(sFBase, fFBase); return; }

        //player.ID.events.OnWheelFriction?.Invoke(active == 1f ? fwdFriction : fFBase, active == 1f ? sideFriction : sFBase);
    }

    // stops the car
    private void Brake(float active)
    {
        player.ID.events.OnWheelBrake?.Invoke(300 * brakeForce * Time.deltaTime * active);
    }

    private void RotImpulse()
    {
        Vector3 impDir = transform.right * steerInput * 0.2f * gasInput;
        rb.AddForce(impDir, ForceMode.VelocityChange);
    }
}
