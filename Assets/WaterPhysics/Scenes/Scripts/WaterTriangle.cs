using UnityEngine;

public enum Submersion { Dry, Partial, Full }

public static class WaterTriangle
{
    public static Submersion Classify(WaterBody water, Vector3 a, Vector3 b, Vector3 c)
    {
        if (water.TryClassifyBoundary(a, b, c, out Submersion state))
            return state;

        float depthA = water.GetSignedDepth(a);
        float depthB = water.GetSignedDepth(b);
        float depthC = water.GetSignedDepth(c);

        if (depthA <= 0f && depthB <= 0f && depthC <= 0f)
            return Submersion.Dry;

        if (depthA >= 0f && depthB >= 0f && depthC >= 0f)
            return Submersion.Full;

        return Submersion.Partial;
    }
}
