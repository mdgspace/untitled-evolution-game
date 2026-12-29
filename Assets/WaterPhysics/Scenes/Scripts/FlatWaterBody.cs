using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class FlatWaterBody : WaterBody
{
    private BoxCollider waterBox;

    // Gizmos can query the pool before Awake runs in Play Mode.
    private Bounds WorldBounds
    {
        get
        {
            if (waterBox == null) waterBox = GetComponent<BoxCollider>();
            return waterBox.bounds;
        }
    }

    public override float GetSurfaceHeight(Vector3 worldPoint)
    {
        return WorldBounds.max.y;
    }

    public override bool ContainsPoint(Vector3 worldPoint)
    {
        return WorldBounds.Contains(worldPoint);
    }

    public override void ClipPartialTriangle(TriangleClipper polygon)
    {
        Bounds pool = WorldBounds;
        // Each plane points inwards: positive signed distance means inside.
        polygon.ClipPlane(new Plane(Vector3.down, pool.max));
        polygon.ClipPlane(new Plane(Vector3.up, pool.min));
        polygon.ClipPlane(new Plane(Vector3.right, pool.min));
        polygon.ClipPlane(new Plane(Vector3.left, pool.max));
        polygon.ClipPlane(new Plane(Vector3.forward, pool.min));
        polygon.ClipPlane(new Plane(Vector3.back, pool.max));
    }

    public override bool TryClassifyBoundary(Vector3 a, Vector3 b, Vector3 c, out Submersion state)
    {
        Bounds pool = WorldBounds;
        Vector3 min = pool.min, max = pool.max;
        Vector3 low = Vector3.Min(a, Vector3.Min(b, c));
        Vector3 high = Vector3.Max(a, Vector3.Max(b, c));

        // Touching a bank, bottom or surface alone has no submerged area.
        state = Submersion.Dry;
        if (high.x <= min.x || low.x >= max.x || high.z <= min.z ||    // completely outside 
            low.z >= max.z || high.y <= min.y || low.y >= max.y)
            return true;

        // Away from the banks and bottom, the shared depth test is sufficient.
        if (low.x >= min.x && high.x <= max.x && low.z >= min.z &&         //goes to WaterTriangle.Classificaion for further classification
            high.z <= max.z && low.y >= min.y)
            return false;

        if (CrossesBox(pool, a, b, c))    //edge case ke liye h unity ka built in uses saperate asis theorm , heavy calculation h to isko edge case le liye rakha h 
            state = Submersion.Partial;
        return true;
    }

    // Separating-axis test. The three box axes were already checked above.
    private static bool CrossesBox(Bounds pool, Vector3 a, Vector3 b, Vector3 c)
    {
        a -= pool.center;
        b -= pool.center;
        c -= pool.center;
        Vector3 e = pool.extents;
        if (Separated(Vector3.Cross(b - a, c - a), e, a, b, c)) return false;

        for (int i = 0; i < 3; i++)
        {
            Vector3 edge = i == 0 ? b - a : i == 1 ? c - b : a - c;
            if (Separated(Vector3.Cross(edge, Vector3.right), e, a, b, c) ||
                Separated(Vector3.Cross(edge, Vector3.up), e, a, b, c) ||
                Separated(Vector3.Cross(edge, Vector3.forward), e, a, b, c))
                return false;
        }
        return true;
    }

    private static bool Separated(Vector3 axis, Vector3 e, Vector3 a, Vector3 b, Vector3 c)
    {
        float r = e.x * Mathf.Abs(axis.x) + e.y * Mathf.Abs(axis.y) + e.z * Mathf.Abs(axis.z);
        if (r == 0f) return false;
        float x = Vector3.Dot(a, axis), y = Vector3.Dot(b, axis), z = Vector3.Dot(c, axis);
        return (x >= r && y >= r && z >= r) || (x <= -r && y <= -r && z <= -r);
    }
}
