using UnityEngine;

public static class HydrostaticPressure
{
    // Exact when depth varies linearly across the clipped triangle.
    public static bool TryGetCenterOfPressure(
        WaterBody water, SubmergedTriangle piece, out Vector3 center)
    {
        float dA = Mathf.Max(0f, water.GetSignedDepth(piece.A));
        float dB = Mathf.Max(0f, water.GetSignedDepth(piece.B));
        float dC = Mathf.Max(0f, water.GetSignedDepth(piece.C));
        float sum = dA + dB + dC;

        if (sum <= 0f || piece.Area <= 0f)
        {
            center = default;
            return false;
        }

        // Each corner gets a quarter, then shares the last quarter by depth.
        float weightB = 0.25f * (1f + dB / sum);
        float weightC = 0.25f * (1f + dC / sum);
        center = piece.A + weightB * (piece.B - piece.A)
                         + weightC * (piece.C - piece.A);
        return true;
    }
}
