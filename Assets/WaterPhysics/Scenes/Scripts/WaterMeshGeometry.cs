using UnityEngine;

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
        float orientation = transform.localToWorldMatrix.determinant < 0f ? -1f : 1f;
        for (int i = 0; i < TriangleCount; i++)
        {
            GetWorldTriangle(i, out Vector3 a, out Vector3 b, out Vector3 c);
            Vector3 centroid = (a + b + c) / 3f;
            Vector3 normal = Vector3.Cross(b - a, c - a).normalized * orientation;

            Gizmos.color = Color.cyan;
            if (showWater)
            {
                switch (WaterTriangle.Classify(previewWater, a, b, c))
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
            Vector3 label = bounds.center + Vector3.up * (bounds.extents.y + 0.08f);
            UnityEditor.Handles.Label(label, $"Dry {dry}   Partial {partial}   Full {submerged}");
        }
    }
#endif
}
// coordinates of vertices we get from here are based on the local space of the mesh ( origin is at cube's center )
