using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public struct ManagerEvents
{
    public Action OnPackingState;
    public Action OnDrivingState;
    public Action OnDeadState;
    public Action OnPaymentState;

    public Action<GameStateEnum> OnSetState;
}
