using UnityEngine;

public abstract class WaterBody : MonoBehaviour
{
    public abstract float GetSurfaceHeight(Vector3 worldPoint);

    public float GetSignedDepth(Vector3 worldPoint)
    {
        return GetSurfaceHeight(worldPoint) - worldPoint.y;
    }
}
