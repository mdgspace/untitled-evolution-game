using UnityEngine;

// World-space snapshot for one clipped triangle in one physics step.
public readonly struct TrianglePressureForce
{
    public readonly SubmergedTriangle Piece;
    public readonly Vector3 Force; // Newtons
    public readonly Vector3 CenterOfPressure;

    public TrianglePressureForce(SubmergedTriangle piece, Vector3 force, Vector3 centerOfPressure)
    {
        Piece = piece;
        Force = force;
        CenterOfPressure = centerOfPressure;
    }
}
