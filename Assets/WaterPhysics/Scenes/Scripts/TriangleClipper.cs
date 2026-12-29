using System.Collections.Generic;
using UnityEngine;

public readonly struct SubmergedTriangle
{
    public readonly Vector3 A, B, C;
    public readonly float Area;
    public Vector3 Centroid => (A + B + C) / 3f;

    public SubmergedTriangle(Vector3 a, Vector3 b, Vector3 c)
    {
        A = a;
        B = b;
        C = c;
        Area = Vector3.Cross(b - a, c - a).magnitude * 0.5f;
    }
}

// Reuse one clipper across triangles. Read Pieces before the next Clip call.
public sealed class TriangleClipper
{
    // A convex polygon gains at most one vertex per plane: 3 + 6 for a box.
    private List<Vector3> input = new List<Vector3>(9); // yaha 9 isliye h kyuki pool ke 6 boundry planes ho sakte h and har plane ek vertex badha sakta h so 3 already h  + 6 = 9 
    private List<Vector3> output = new List<Vector3>(9);
    private readonly List<SubmergedTriangle> pieces = new List<SubmergedTriangle>(7);    // a convex ploygon with n vertices can be divided into n-2 polygons and here n can be 9 atmax
    public IReadOnlyList<SubmergedTriangle> Pieces => pieces;

    public Submersion Clip(WaterBody water, Vector3 a, Vector3 b, Vector3 c)
    {
        pieces.Clear();
        Submersion state = WaterTriangle.Classify(water, a, b, c);
        if (state == Submersion.Dry) return state;

        input.Clear();
        input.Add(a);
        input.Add(b);
        input.Add(c);
        if (state == Submersion.Partial)
            water.ClipPartialTriangle(this);

        // Fan triangulation keeps the original winding and adds no waterline cap.
        for (int i = 1; i + 1 < input.Count; i++)
        {
            var piece = new SubmergedTriangle(input[0], input[i], input[i + 1]);
            if (piece.Area > 0f) pieces.Add(piece);
        }
        return pieces.Count == 0 ? Submersion.Dry : state;
    }

    // Sutherland-Hodgman clipping against one plane, including its boundary.
    public void ClipPlane(Plane plane)
    {
        if (input.Count == 0) return;
        output.Clear();
        Vector3 from = input[input.Count - 1];
        float dFrom = plane.GetDistanceToPoint(from);

        foreach (Vector3 to in input)
        {
            float dTo = plane.GetDistanceToPoint(to);
            // Strict sign changes avoid adding a vertex on the plane twice.
            if ((dFrom < 0f && dTo > 0f) || (dFrom > 0f && dTo < 0f))
            {
                float t = dFrom / (dFrom - dTo);
                output.Add(Vector3.Lerp(from, to, t));
            }
            if (dTo >= 0f) output.Add(to);

            from = to;
            dFrom = dTo;
        }

        var previous = input;
        input = output;
        output = previous;
    }
}
