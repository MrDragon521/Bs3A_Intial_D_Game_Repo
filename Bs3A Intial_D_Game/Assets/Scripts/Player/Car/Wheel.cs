using UnityEngine;
using System;

[RequireComponent(typeof(WheelCollider))]
public class Wheel : SystemManager
{
    public GameObject mesh;
    [HideInInspector]
    public WheelCollider wheelCollider;

    public enum Axel
    {
        Front,
        Rear
    }

    public Axel axel = Axel.Front;

    protected override void Awake()
    {
        base.Awake();
        wheelCollider = GetComponent<WheelCollider>();
    }

    private void OnEnable()
    {
        player.ID.events.OnWheelBrake += WheelBrake;
        player.ID.events.OnWheelFriction += WheelFriction;

        if (axel == Axel.Rear)
        {
            player.ID.events.OnWheelDrive += WheelDrive;
        }

        if (axel == Axel.Front)
        {
            player.ID.events.OnWheelAngle += WheelAngle;
        }

    }

    private void OnDisable()
    {
        player.ID.events.OnWheelBrake -= WheelBrake;
        player.ID.events.OnWheelFriction -= WheelFriction;

        if (axel == Axel.Rear)
        {
            player.ID.events.OnWheelDrive -= WheelDrive;
        }

        if (axel == Axel.Front)
        {
            player.ID.events.OnWheelAngle -= WheelAngle;
        }
    }

    private void WheelDrive(float vectorDir)
    {
        GetComponent<WheelCollider>().motorTorque = vectorDir;
    }

    private void WheelAngle(float angle)
    {
        GetComponent<WheelCollider>().steerAngle = angle;
    }

    private void WheelBrake(float force)
    {
        GetComponent<WheelCollider>().brakeTorque = force;
    }

    private void WheelFriction(WheelFrictionCurve sFriction, WheelFrictionCurve fFriction)
    {
        Debug.Log("worky");
        GetComponent<WheelCollider>().sidewaysFriction = sFriction;
        GetComponent<WheelCollider>().forwardFriction = fFriction;
    }
}
