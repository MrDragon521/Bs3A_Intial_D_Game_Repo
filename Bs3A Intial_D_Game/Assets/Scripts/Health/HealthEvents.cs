using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public struct HealthEvents
{
    public Action<int> OnSetHealthBar;
    public Action<int> OnSetMaxHealthBar;

    public Action<int> OnDamage;
    public Action<int> OnSetHealth;
    public Action<int> OnAddHealth;
    public Action OnDeath;
}
