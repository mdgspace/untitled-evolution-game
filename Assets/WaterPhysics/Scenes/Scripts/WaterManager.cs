using System.Collections.Generic;
using UnityEngine;

public class WaterManager : MonoBehaviour
{
    [SerializeField] private WaterDetector detector;  // serialise field usko inspoector me ddikhane ke liye
    private readonly Dictionary<WaterDetector, WaterBody> registered = new();
    private readonly TriangleClipper clipper = new();

    // The caller owns the list. Each request replaces the previous step's results.
    public void CollectForces(WaterDetector entity, List<TrianglePressureForce> results)
    {
        results.Clear();
        if (!isActiveAndEnabled || entity == null || !entity.isActiveAndEnabled ||
            !registered.TryGetValue(entity, out WaterBody water) ||
            water == null || !water.isActiveAndEnabled ||
            !entity.TryGetComponent(out WaterMeshGeometry mesh) || !mesh.isActiveAndEnabled)
            return;

        float specificWeight = water.SpecificWeight;
        float orientation = mesh.transform.localToWorldMatrix.determinant < 0f ? -1f : 1f;
        for (int i = 0; i < mesh.TriangleCount; i++)
        {
            mesh.GetWorldTriangle(i, out Vector3 a, out Vector3 b, out Vector3 c);
            if (clipper.Clip(water, a, b, c) == Submersion.Dry) continue;

            Vector3 normal = Vector3.Cross(b - a, c - a).normalized * orientation;
            for (int j = 0; j < clipper.Pieces.Count; j++)
                results.Add(HydrostaticPressure.CalculateForce(
                    water, clipper.Pieces[j], normal, specificWeight));
        }
    }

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
