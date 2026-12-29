using UnityEngine;

public static class HydrostaticPressure
{
    public static TrianglePressureForce CalculateForce(
        WaterBody water, SubmergedTriangle piece, Vector3 outwardNormal, float specificWeight)
    {
        Vector3 force = CalculateForce(water, piece, outwardNormal, specificWeight, out Vector3 center);
        return new TrianglePressureForce(piece, force, center);
    }

    // Supply the original triangle's outward unit normal in world space.
    public static Vector3 CalculateForce(
        WaterBody water, SubmergedTriangle piece, Vector3 outwardNormal,
        float specificWeight, out Vector3 center)
    {
        if (!TryGetPressureGeometry(water, piece, out center, out float meanDepth))
            return Vector3.zero;

        float meanPressure = specificWeight * meanDepth;
        float magnitude = meanPressure * piece.Area;
        return -outwardNormal * magnitude;
    }

    public static bool TryGetCenterOfPressure(
        WaterBody water, SubmergedTriangle piece, out Vector3 center)    // center is another result of this function which is center of pressure
    {
        return TryGetPressureGeometry(water, piece, out center, out _);
    }

    // Exact when depth varies linearly across the clipped triangle.
    private static bool TryGetPressureGeometry(
        WaterBody water, SubmergedTriangle piece, out Vector3 center, out float meanDepth)
    {
        float dA = Mathf.Max(0f, water.GetSignedDepth(piece.A));
        float dB = Mathf.Max(0f, water.GetSignedDepth(piece.B));
        float dC = Mathf.Max(0f, water.GetSignedDepth(piece.C));
        float sum = dA + dB + dC;
        meanDepth = sum / 3f;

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
