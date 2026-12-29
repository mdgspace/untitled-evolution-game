using System;
using UnityEngine;

public class WaterDetector : MonoBehaviour
{
    public event Action<WaterBody> EnteredWater;
    public event Action<WaterBody> ExitedWater;

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out WaterBody water))
        {
            Debug.Log($"{name} entered {water.name}", this);
            EnteredWater?.Invoke(water);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent(out WaterBody water))
        {
            Debug.Log($"{name} exited {water.name}", this);
            ExitedWater?.Invoke(water);
        }
    }
}
