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
}
