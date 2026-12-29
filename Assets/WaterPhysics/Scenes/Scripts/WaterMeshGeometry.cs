using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

[RequireComponent(typeof(MeshFilter))]
public class WaterMeshGeometry : MonoBehaviour
{
    private Vector3[] vertices;
    private int[] indices = System.Array.Empty<int>();

    public int TriangleCount => indices.Length / 3;

    private void Awake()
    {
        Mesh mesh = GetComponent<MeshFilter>().sharedMesh;    // shared mesh because /mesh can create copy of that instance of mesh
        if (mesh == null || !mesh.isReadable)
        {
            Debug.LogError("Water geometry needs a readable mesh.", this);
            enabled = false;
            return;
        }

        CacheGeometry(mesh);

#if UNITY_EDITOR       // only for debugging purpose
        int corners = new System.Collections.Generic.HashSet<Vector3>(vertices).Count;     //hashset me unique values jati h
        Debug.Log($"{name}: {vertices.Length} vertices, {corners} unique positions, " +
                  $"{indices.Length} indices, {TriangleCount} triangles.", this);
        if (TriangleCount > 0)
        {
            GetLocalTriangle(0, out Vector3 a, out Vector3 b, out Vector3 c);
            Debug.Log($"First triangle [{indices[0]}, {indices[1]}, {indices[2]}]: {a}, {b}, {c}", this);
        }
#endif     //ends the editor only debugging section
    }

    private void CacheGeometry(Mesh mesh)
    {
        vertices = mesh.vertices;
        indices = mesh.triangles;
    }

    public void GetLocalTriangle(int triangle, out Vector3 a, out Vector3 b, out Vector3 c)
    {
        int start = triangle * 3;
        a = vertices[indices[start]];
        b = vertices[indices[start + 1]];
        c = vertices[indices[start + 2]];
    }

    public void GetWorldTriangle(int triangle, out Vector3 a, out Vector3 b, out Vector3 c)
    {
        GetLocalTriangle(triangle, out a, out b, out c);
        a = transform.TransformPoint(a);
        b = transform.TransformPoint(b);
        c = transform.TransformPoint(c);
    }

#if UNITY_EDITOR
    [SerializeField] private WaterBody previewWater;
    [SerializeField] private bool showClippedTriangles = true;
    private readonly TriangleClipper clipper = new TriangleClipper();
    private Mesh previewMesh;

    private void OnDrawGizmosSelected()
    {
        // In Edit Mode, Awake hasn't populated the arrays yet.
        if (!Application.isPlaying)
        {
            Mesh mesh = GetComponent<MeshFilter>().sharedMesh;
            if (mesh == null || !mesh.isReadable) return;
            if (mesh != previewMesh)
            {
                CacheGeometry(mesh);
                previewMesh = mesh;
            }
        }

        bool showWater = previewWater != null && previewWater.isActiveAndEnabled;
        int dry = 0, partial = 0, submerged = 0;
        int pieceCount = 0;
        float wetArea = 0f;
        float specificWeight = showWater ? previewWater.SpecificWeight : 0f;
        Vector3 netForce = Vector3.zero;
        float orientation = transform.localToWorldMatrix.determinant < 0f ? -1f : 1f;
        for (int i = 0; i < TriangleCount; i++)
        {
            GetWorldTriangle(i, out Vector3 a, out Vector3 b, out Vector3 c);
            Vector3 centroid = (a + b + c) / 3f;
            Vector3 normal = Vector3.Cross(b - a, c - a).normalized * orientation;

            Gizmos.color = Color.cyan;
            if (showWater)
            {
                Submersion state = showClippedTriangles
                    ? clipper.Clip(previewWater, a, b, c)
                    : WaterTriangle.Classify(previewWater, a, b, c);
                switch (state)
                {
                    case Submersion.Dry:
                        dry++;
                        Gizmos.color = Color.green;
                        break;
                    case Submersion.Partial:
                        partial++;
                        Gizmos.color = new Color(1f, 0.45f, 0f);
                        break;
                    case Submersion.Full:
                        submerged++;
                        Gizmos.color = new Color(0.1f, 0.65f, 1f);
                        break;
                }

                if (showClippedTriangles)
                {
                    // Faint source outline, bright wet pieces with their own centroids.
                    Gizmos.color = new Color(1f, 1f, 1f, 0.3f);
                    Gizmos.DrawLine(a, b);
                    Gizmos.DrawLine(b, c);
                    Gizmos.DrawLine(c, a);
                    for (int j = 0; j < clipper.Pieces.Count; j++)
                    {
                        SubmergedTriangle piece = clipper.Pieces[j];
                        wetArea += piece.Area;
                        pieceCount++;
                        TrianglePressureForce result = HydrostaticPressure.CalculateForce(
                            previewWater, piece, normal, specificWeight);
                        netForce += result.Force;
                        DrawWetPiece(result, normal);
                    }
                    continue;
                }

                // Inset the outlines so neighbours never paint over a shared edge.
                a = Vector3.Lerp(a, centroid, 0.06f);
                b = Vector3.Lerp(b, centroid, 0.06f);
                c = Vector3.Lerp(c, centroid, 0.06f);
            }
            Gizmos.DrawLine(a, b);
            Gizmos.DrawLine(b, c);
            Gizmos.DrawLine(c, a);

            Gizmos.color = Color.yellow;
            Gizmos.DrawSphere(centroid, 0.025f);

            Gizmos.color = Color.magenta;
            Gizmos.DrawRay(centroid, normal * 0.35f);
        }

        if (showWater && TryGetComponent(out Renderer meshRenderer))
        {
            Bounds bounds = meshRenderer.bounds;
            string counts = $"Dry {dry}   Partial {partial}   Full {submerged}";
            if (showClippedTriangles)
                counts += $"\nWet pieces {pieceCount}   Area {wetArea:F3} m²" +
                          "\nYellow dot = centroid   Red ring = center of pressure" +
                          $"\nGreen arrows = pressure forces   Net {netForce:F1} N";
            Vector3 top = bounds.center + Vector3.up * bounds.extents.y;
            Vector3 offset = Camera.current.transform.up * (HandleUtility.GetHandleSize(top) * 0.75f);
            Handles.Label(top + offset, counts, EditorStyles.helpBox);
        }
    }

    private static void DrawWetPiece(in TrianglePressureForce result, Vector3 normal)
    {
        SubmergedTriangle piece = result.Piece;
        Vector3 pressureCenter = result.CenterOfPressure;
        Vector3 force = result.Force;
        // Draw through the pool material, with the far side of the cube dimmed.
        Vector3 center = piece.Centroid;
        bool front = Vector3.Dot(normal, Camera.current.transform.position - center) > 0f;
        float alpha = front ? 1f : 0.25f;
        using (new Handles.DrawingScope(new Color(0f, 1f, 1f, alpha)))
        {
            Handles.DrawLine(piece.A, piece.B, 2f);
            Handles.DrawLine(piece.B, piece.C, 2f);
            Handles.DrawLine(piece.C, piece.A, 2f);
            Handles.color = new Color(1f, 0f, 1f, alpha);
            Handles.DrawLine(center, center + normal * 0.2f, 2f);
            Handles.color = new Color(1f, 1f, 0f, alpha);
            Handles.SphereHandleCap(0, center, Quaternion.identity, 0.04f, EventType.Repaint);

            if (force.sqrMagnitude > 0f)
            {
                // Cap only the display length so deep-water arrows fit the test cube.
                float length = Mathf.Min(force.magnitude * 0.00015f, 0.65f);
                Handles.color = new Color(0.15f, 1f, 0.2f, alpha);
                Handles.ArrowHandleCap(0, pressureCenter, Quaternion.FromToRotation(Vector3.forward, -normal),
                                       length, EventType.Repaint);
                Handles.color = new Color(1f, 0.15f, 0.1f, alpha);
                Handles.DrawWireDisc(pressureCenter, Camera.current.transform.forward, 0.026f, 3f);
            }
        }
    }
#endif
}
// coordinates of vertices we get from here are based on the local space of the mesh ( origin is at cube's center )
