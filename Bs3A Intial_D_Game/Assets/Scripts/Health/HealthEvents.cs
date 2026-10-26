using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public struct HealthEvents
{
    public Action<int> OnDamageEvent;
    public Action<int> OnHealEvent;
    public Action OnDeathEvent;
}
