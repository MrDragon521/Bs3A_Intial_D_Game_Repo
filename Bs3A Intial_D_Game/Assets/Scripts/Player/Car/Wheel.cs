using UnityEngine;
using System;

public class Wheel : SystemManager
{
    public GameObject mesh;
    public WheelCollider collider;

    public enum Axel
    {
        Front,
        Reer
    }

    public Axel axel = Axel.Front;

    protected override void Awake()
    {
        base.Awake();
        collider = GetComponent<WheelCollider>();
    }

    private void OnEnable()
    {
        player.ID.events.OnWheelBrake += WheelBrake;
        player.ID.events.OnWheelFriction += WheelFriction;

        if (axel == Axel.Reer)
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

        if (axel == Axel.Reer)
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
        collider.motorTorque = vectorDir;
    }

    private void WheelAngle(float angle)
    {
        collider.steerAngle = angle;
    }

    private void WheelBrake(float force)
    {
        collider.brakeTorque = force;
    }

    private void WheelFriction(WheelFrictionCurve sFriction, WheelFrictionCurve fFriction)
    {
        collider.sidewaysFriction = sFriction;
        collider.forwardFriction = fFriction;
    }
}
