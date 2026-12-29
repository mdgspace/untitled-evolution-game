using System.Collections.Generic;
using UnityEngine;

public class WaterManager : MonoBehaviour
{
    [SerializeField] private WaterDetector detector;  // serialise field usko inspoector me ddikhane ke liye
    private readonly Dictionary<WaterDetector, WaterBody> registered = new();

    private void OnEnable()
    {
        if (detector == null)
        {
            Debug.LogError("Assign a WaterDetector to WaterManager.", this);
            return;
        }

        detector.EnteredWater += Register;
        detector.ExitedWater += Unregister;
    }

    private void OnDisable()
    {
        if (detector != null)
        {
            detector.EnteredWater -= Register;
            detector.ExitedWater -= Unregister;
        }

        registered.Clear();
    }

    private void Register(WaterBody water)
    {
        if (registered.TryAdd(detector, water))
        {
            Debug.Log($"Registered {detector.name} in {water.name}. Count = {registered.Count}", this);
        }
    }

    private void Unregister(WaterBody water)
    {
        if (registered.TryGetValue(detector, out WaterBody current) && current == water)
        {
            registered.Remove(detector);
            Debug.Log($"Unregistered {detector.name} from {water.name}. Count = {registered.Count}", this);
        }
    }
}
