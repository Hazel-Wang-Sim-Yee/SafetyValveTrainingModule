using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class HoseTubeRenderer : MonoBehaviour
{
    [SerializeField] private HosePhysics hosePhysics;

    [Header("Tube Shape")]
    [SerializeField] private float radius = 0.03f;
    [SerializeField] private int radialSegments = 8;

    private Mesh mesh;

    private void Awake()
    {
        mesh = new Mesh();
        mesh.name = "Hose Tube Mesh";
        GetComponent<MeshFilter>().mesh = mesh;
    }

    private void LateUpdate()
    {
        if (hosePhysics == null || hosePhysics.Points == null || hosePhysics.Points.Length < 2)
            return;

        GenerateTube(hosePhysics.Points);
    }

    private void GenerateTube(Vector3[] points)
    {
        int rings = points.Length;
        int vertsPerRing = radialSegments;

        Vector3[] vertices = new Vector3[rings * vertsPerRing];
        Vector3[] normals = new Vector3[rings * vertsPerRing];
        Vector2[] uvs = new Vector2[rings * vertsPerRing];
        int[] triangles = new int[(rings - 1) * radialSegments * 6];

        for (int i = 0; i < rings; i++)
        {
            Vector3 forward;

            if (i == 0)
                forward = (points[i + 1] - points[i]).normalized;
            else if (i == rings - 1)
                forward = (points[i] - points[i - 1]).normalized;
            else
                forward = (points[i + 1] - points[i - 1]).normalized;

            Vector3 up = Vector3.up;
            if (Mathf.Abs(Vector3.Dot(forward, up)) > 0.95f)
                up = Vector3.right;

            Vector3 right = Vector3.Cross(up, forward).normalized;
            Vector3 normalUp = Vector3.Cross(forward, right).normalized;

            for (int j = 0; j < radialSegments; j++)
            {
                float angle = (j / (float)radialSegments) * Mathf.PI * 2f;
                Vector3 localOffset = Mathf.Cos(angle) * right * radius + Mathf.Sin(angle) * normalUp * radius;

                int index = i * vertsPerRing + j;
                vertices[index] = transform.InverseTransformPoint(points[i] + localOffset);
                normals[index] = localOffset.normalized;
                uvs[index] = new Vector2(j / (float)radialSegments, i / (float)(rings - 1));
            }
        }

        int triIndex = 0;

        for (int i = 0; i < rings - 1; i++)
        {
            for (int j = 0; j < radialSegments; j++)
            {
                int current = i * vertsPerRing + j;
                int next = i * vertsPerRing + (j + 1) % radialSegments;
                int currentTop = (i + 1) * vertsPerRing + j;
                int nextTop = (i + 1) * vertsPerRing + (j + 1) % radialSegments;

                triangles[triIndex++] = current;
                triangles[triIndex++] = currentTop;
                triangles[triIndex++] = nextTop;

                triangles[triIndex++] = current;
                triangles[triIndex++] = nextTop;
                triangles[triIndex++] = next;
            }
        }

        mesh.Clear();
        mesh.vertices = vertices;
        mesh.normals = normals;
        mesh.uv = uvs;
        mesh.triangles = triangles;
        mesh.RecalculateBounds();
    }
}