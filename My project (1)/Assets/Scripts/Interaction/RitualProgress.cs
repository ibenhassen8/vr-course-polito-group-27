using System;
using UnityEngine;

// Il punto a cui e' arrivato il rituale (un numero che sale: 0, 1, 2...).
// Gli oggetti interattivi lo leggono per sapere se sono gia' disponibili,
// e lo fanno avanzare quando il giocatore completa il loro passo.
public static class RitualProgress
{
    public static int Step { get; private set; }
    public static event Action<int> StepChanged;

    // Porta il rituale almeno al passo indicato (non torna mai indietro).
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
