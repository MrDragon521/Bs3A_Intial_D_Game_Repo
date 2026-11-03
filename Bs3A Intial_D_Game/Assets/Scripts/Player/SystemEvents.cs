using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public struct SystemEvents
{
    // Controlls
    public Action<float> OnThrottleInput;
    public Action<float> OnSteerInput;
    public Action<float> OnBrakeInput;
    public Action<float> OnDriftInput;

    // Wheels
    public Action<float> OnWheelDrive;
    public Action<float> OnWheelAngle;
    public Action<float> OnWheelBrake;
    public Action<float, float> OnWheelFriction;
}
