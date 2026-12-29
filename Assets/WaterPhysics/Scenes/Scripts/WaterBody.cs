using UnityEngine;

public abstract class WaterBody : MonoBehaviour
{
    [SerializeField, Min(0f), Tooltip("Fluid density in kg/m³")]
    private float density = 1000f;

    // Weight per cubic metre (N/m³). Depth is measured along world Y.
    public float SpecificWeight => density * Mathf.Max(0f, -Physics.gravity.y);

    public abstract float GetSurfaceHeight(Vector3 worldPoint);

    public virtual float GetSignedDepth(Vector3 worldPoint)
    {
        return GetSurfaceHeight(worldPoint) - worldPoint.y;
    }

    public abstract bool ContainsPoint(Vector3 worldPoint);

    // Keep the part of this polygon inside the water volume.
    public abstract void ClipPartialTriangle(TriangleClipper polygon);

    // Return true with the final state when banks, bottom or a curved surface
    // require a shape-specific test. Return false to use the three vertex depths.
    public abstract bool TryClassifyBoundary(Vector3 a, Vector3 b, Vector3 c, out Submersion state);
}
