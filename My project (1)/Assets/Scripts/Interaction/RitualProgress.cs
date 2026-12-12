using System;
using UnityEngine;

public static class RitualProgress
{
    public static int Step { get; private set; }
    public static event Action<int> StepChanged;

    
    public static void Reach(int step)
    {
        if (step <= Step) return;
        Step = step;
        StepChanged?.Invoke(Step);
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetOnPlay()
    {
        Step = 0;
        StepChanged = null;
    }
}
