using UnityEngine;

public class HosePhysics : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform startPoint;
    [SerializeField] private Transform endPoint;

    [Header("Shape")]
    [SerializeField] private int segmentCount = 20;
    [SerializeField] private float slack = 0.15f;
    [SerializeField] private int solveIterations = 12;

    [Header("Collision")]
    [SerializeField] private float pointRadius = 0.03f;
    [SerializeField] private LayerMask collisionMask = ~0;
    [SerializeField] private float surfaceOffset = 0.002f;

    [Header("Update")]
    [SerializeField] private float moveThreshold = 0.001f;

    public Vector3[] Points => points;

    private Vector3[] points;
    private float[] segmentLengths;

    private Vector3 lastStartPos;
    private Vector3 lastEndPos;
    private bool initialized = false;

    private void Start()
    {
        if (startPoint == null || endPoint == null)
        {
            Debug.LogError("HosePhysics: Start Point or End Point is missing.");
            enabled = false;
            return;
        }

        InitializeHose();
        ForceRebuild();
    }

    private void LateUpdate()
    {
        if (!initialized) return;

        bool moved =
            (startPoint.position - lastStartPos).sqrMagnitude > moveThreshold * moveThreshold ||
            (endPoint.position - lastEndPos).sqrMagnitude > moveThreshold * moveThreshold;

        if (moved)
        {
            RebuildHoseShape();
            lastStartPos = startPoint.position;
            lastEndPos = endPoint.position;
        }
    }

    private void InitializeHose()
    {
        points = new Vector3[segmentCount];
        segmentLengths = new float[segmentCount - 1];

        for (int i = 0; i < segmentCount; i++)
        {
            float t = i / (float)(segmentCount - 1);
            points[i] = Vector3.Lerp(startPoint.position, endPoint.position, t);
        }

        float directDistance = Vector3.Distance(startPoint.position, endPoint.position);
        float totalLength = directDistance + slack;
        float eachLength = totalLength / (segmentCount - 1);

        for (int i = 0; i < segmentLengths.Length; i++)
        {
            segmentLengths[i] = eachLength;
        }

        lastStartPos = startPoint.position;
        lastEndPos = endPoint.position;
        initialized = true;
    }

    public void ForceRebuild()
    {
        if (!initialized) return;

        RebuildHoseShape();
        lastStartPos = startPoint.position;
        lastEndPos = endPoint.position;
    }

    private void RebuildHoseShape()
    {
        Vector3 start = startPoint.position;
        Vector3 end = endPoint.position;

        // Step 1: start from a simple curved shape between endpoints
        for (int i = 0; i < segmentCount; i++)
        {
            float t = i / (float)(segmentCount - 1);
            Vector3 pos = Vector3.Lerp(start, end, t);

            // slight sag so it looks like a hose, but no physics
            float sag = Mathf.Sin(t * Mathf.PI) * slack;
            pos += Vector3.down * sag;

            points[i] = pos;
        }

        points[0] = start;
        points[segmentCount - 1] = end;

        // Step 2: solve distance constraints + collision a few times
        for (int iter = 0; iter < solveIterations; iter++)
        {
            ApplySegmentConstraints();
            ApplyCollisions();

            points[0] = start;
            points[segmentCount - 1] = end;
        }
    }

    private void ApplySegmentConstraints()
    {
        for (int i = 0; i < points.Length - 1; i++)
        {
            Vector3 p1 = points[i];
            Vector3 p2 = points[i + 1];

            Vector3 delta = p2 - p1;
            float dist = delta.magnitude;

            if (dist < 0.0001f)
                continue;

            float targetLength = segmentLengths[i];
            float error = dist - targetLength;
            Vector3 correction = delta.normalized * error;

            if (i == 0)
            {
                points[i + 1] -= correction;
            }
            else if (i + 1 == points.Length - 1)
            {
                points[i] += correction;
            }
            else
            {
                points[i] += correction * 0.5f;
                points[i + 1] -= correction * 0.5f;
            }
        }
    }

    private void ApplyCollisions()
    {
        for (int i = 1; i < points.Length - 1; i++)
        {
            Vector3 p = points[i];

            Collider[] hits = Physics.OverlapSphere(
                p,
                pointRadius,
                collisionMask,
                QueryTriggerInteraction.Ignore
            );

            for (int h = 0; h < hits.Length; h++)
            {
                Collider col = hits[h];
                Vector3 closest = col.ClosestPoint(p);

                Vector3 pushDir = p - closest;
                float dist = pushDir.magnitude;

                if (dist < pointRadius)
                {
                    if (dist < 0.0001f)
                    {
                        pushDir = Vector3.up;
                        dist = 0.0001f;
                    }

                    float pushAmount = (pointRadius - dist) + surfaceOffset;
                    p += pushDir.normalized * pushAmount;
                }
            }

            points[i] = p;
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (points == null) return;

        Gizmos.color = Color.yellow;
        for (int i = 0; i < points.Length; i++)
        {
            Gizmos.DrawWireSphere(points[i], pointRadius);
        }
    }
}