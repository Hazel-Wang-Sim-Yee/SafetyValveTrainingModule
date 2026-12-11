using System.Collections.Generic;
using UnityEngine;

public class KeyboardDebugHands : MonoBehaviour
{
    [Header("Spawn")]
    [SerializeField] private Transform playerRoot;
    [SerializeField] private Camera referenceCamera;
    [SerializeField] private bool createVisibleDebugMeshes = true;

    [Header("Starting Offsets (local to player root)")]
    [SerializeField] private Vector3 leftStartOffset = new Vector3(-0.25f, 1.2f, 0.5f);
    [SerializeField] private Vector3 rightStartOffset = new Vector3(0.25f, 1.2f, 0.5f);

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 1.2f;
    [SerializeField] private float fastMultiplier = 2.5f;

    [Header("Rotation")]
    [SerializeField] private bool enableRotation = true;
    [SerializeField] private float rotateSpeed = 90f;

    [Header("Grab")]
    [SerializeField] private float grabRadius = 0.12f;
    [SerializeField] private float heldFollowSpeed = 30f;
    [SerializeField] private float heldRotateSpeed = 30f;
    [SerializeField] private LayerMask grabbableLayers = ~0;
    [SerializeField] private bool requireRigidbody = true;

    [Header("Debug")]
    [SerializeField] private bool controlLeftHand = true;

    private Transform leftHand;
    private Transform rightHand;

    private Vector3 leftInitialLocalPos;
    private Quaternion leftInitialLocalRot;
    private Vector3 rightInitialLocalPos;
    private Quaternion rightInitialLocalRot;

    private DebugHandRuntime leftRuntime;
    private DebugHandRuntime rightRuntime;

    private void Start()
    {
        if (playerRoot == null)
        {
            if (Camera.main != null)
                playerRoot = Camera.main.transform.parent != null ? Camera.main.transform.parent : Camera.main.transform;
            else
                playerRoot = transform;
        }

        if (referenceCamera == null && Camera.main != null)
            referenceCamera = Camera.main;

        CreateDebugHands();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            controlLeftHand = !controlLeftHand;
            Debug.Log("Controlling " + (controlLeftHand ? "LEFT" : "RIGHT") + " debug hand");
        }

        DebugHandRuntime activeHand = controlLeftHand ? leftRuntime : rightRuntime;
        if (activeHand == null) return;

        HandleMovement(activeHand.HandTransform);
        HandleRotation(activeHand.HandTransform);
        HandleReset(activeHand.HandTransform);

        if (Input.GetKeyDown(KeyCode.P))
        {
            if (activeHand.HasGrabbedObject)
                activeHand.Release();
            else
                activeHand.TryGrabNearest(grabRadius, grabbableLayers, requireRigidbody);
        }
    }

    private void FixedUpdate()
    {
        if (leftRuntime != null)
            leftRuntime.FixedTick(heldFollowSpeed, heldRotateSpeed);

        if (rightRuntime != null)
            rightRuntime.FixedTick(heldFollowSpeed, heldRotateSpeed);
    }

    private void CreateDebugHands()
    {
        leftHand = CreateOneHand("DebugLeftHand", leftStartOffset, true, out leftRuntime);
        rightHand = CreateOneHand("DebugRightHand", rightStartOffset, false, out rightRuntime);

        leftInitialLocalPos = leftHand.localPosition;
        leftInitialLocalRot = leftHand.localRotation;
        rightInitialLocalPos = rightHand.localPosition;
        rightInitialLocalRot = rightHand.localRotation;
    }

    private Transform CreateOneHand(string objName, Vector3 localOffset, bool isLeft, out DebugHandRuntime runtime)
    {
        GameObject hand = new GameObject(objName);
        hand.transform.SetParent(playerRoot, false);
        hand.transform.localPosition = localOffset;
        hand.transform.localRotation = Quaternion.identity;

        SphereCollider trigger = hand.AddComponent<SphereCollider>();
        trigger.isTrigger = true;
        trigger.radius = grabRadius;

        Rigidbody handRb = hand.AddComponent<Rigidbody>();
        handRb.isKinematic = true;
        handRb.useGravity = false;

        if (createVisibleDebugMeshes)
        {
            GameObject visual = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            visual.name = "Visual";
            visual.transform.SetParent(hand.transform, false);
            visual.transform.localPosition = Vector3.zero;
            visual.transform.localRotation = Quaternion.identity;
            visual.transform.localScale = Vector3.one * 0.12f;

            Collider visualCol = visual.GetComponent<Collider>();
            if (visualCol != null)
                Destroy(visualCol);

            Renderer r = visual.GetComponent<Renderer>();
            if (r != null)
            {
                Material m = new Material(Shader.Find("Standard"));
                m.color = isLeft ? new Color(0.3f, 0.7f, 1f) : new Color(1f, 0.5f, 0.3f);
                r.material = m;
            }
        }

        runtime = hand.AddComponent<DebugHandRuntime>();
        return hand.transform;
    }

    private void HandleMovement(Transform target)
    {
        float x = 0f;
        float y = 0f;
        float z = 0f;

        if (Input.GetKey(KeyCode.J)) x -= 1f;
        if (Input.GetKey(KeyCode.L)) x += 1f;
        if (Input.GetKey(KeyCode.U)) y += 1f;
        if (Input.GetKey(KeyCode.O)) y -= 1f;
        if (Input.GetKey(KeyCode.I)) z += 1f;
        if (Input.GetKey(KeyCode.K)) z -= 1f;

        Vector3 input = new Vector3(x, y, z);
        if (input.sqrMagnitude <= 0f) return;

        float speed = moveSpeed;
        if (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift))
            speed *= fastMultiplier;

        Vector3 localMove = input.normalized * speed * Time.deltaTime;
        target.localPosition += localMove;
    }

    private void HandleRotation(Transform target)
    {
        if (!enableRotation) return;

        float pitch = 0f;
        float yaw = 0f;
        float roll = 0f;

        if (Input.GetKey(KeyCode.Keypad8)) pitch -= 1f;
        if (Input.GetKey(KeyCode.Keypad2)) pitch += 1f;
        if (Input.GetKey(KeyCode.Keypad4)) yaw -= 1f;
        if (Input.GetKey(KeyCode.Keypad6)) yaw += 1f;
        if (Input.GetKey(KeyCode.Keypad7)) roll -= 1f;
        if (Input.GetKey(KeyCode.Keypad9)) roll += 1f;

        Vector3 deltaEuler = new Vector3(pitch, yaw, roll) * rotateSpeed * Time.deltaTime;
        if (deltaEuler.sqrMagnitude <= 0f) return;

        target.localRotation *= Quaternion.Euler(deltaEuler);
    }

    private void HandleReset(Transform target)
    {
        if (!Input.GetKeyDown(KeyCode.Backspace)) return;

        if (target == leftHand)
        {
            if (leftRuntime != null && leftRuntime.HasGrabbedObject)
                leftRuntime.Release();

            leftHand.localPosition = leftInitialLocalPos;
            leftHand.localRotation = leftInitialLocalRot;
            Debug.Log("Reset LEFT debug hand");
        }
        else
        {
            if (rightRuntime != null && rightRuntime.HasGrabbedObject)
                rightRuntime.Release();

            rightHand.localPosition = rightInitialLocalPos;
            rightHand.localRotation = rightInitialLocalRot;
            Debug.Log("Reset RIGHT debug hand");
        }
    }

    public Transform GetLeftHand() => leftHand;
    public Transform GetRightHand() => rightHand;
}

public class DebugHandRuntime : MonoBehaviour
{
    private readonly List<Rigidbody> candidates = new List<Rigidbody>();

    private Rigidbody heldBody;
    private Transform heldOriginalParent;
    private bool heldOriginalKinematic;
    private bool heldOriginalGravity;
    private CollisionDetectionMode heldOriginalCollisionMode;
    private RigidbodyInterpolation heldOriginalInterpolation;

    public Transform HandTransform => transform;
    public bool HasGrabbedObject => heldBody != null;

    private void OnTriggerEnter(Collider other)
    {
        Rigidbody rb = other.attachedRigidbody;
        if (rb == null) return;
        if (rb == GetComponent<Rigidbody>()) return;

        if (!candidates.Contains(rb))
            candidates.Add(rb);
    }

    private void OnTriggerExit(Collider other)
    {
        Rigidbody rb = other.attachedRigidbody;
        if (rb == null) return;

        candidates.Remove(rb);
    }

    public void TryGrabNearest(float radius, LayerMask layers, bool requireRigidbody)
    {
        if (heldBody != null) return;

        CleanupNullCandidates();

        Rigidbody nearest = null;
        float nearestSqr = float.MaxValue;

        Collider[] hits = Physics.OverlapSphere(transform.position, radius, layers, QueryTriggerInteraction.Ignore);
        for (int i = 0; i < hits.Length; i++)
        {
            Rigidbody rb = hits[i].attachedRigidbody;
            if (requireRigidbody && rb == null)
                continue;

            if (rb == null)
                continue;

            if (rb == GetComponent<Rigidbody>())
                continue;

            float sqr = (rb.worldCenterOfMass - transform.position).sqrMagnitude;
            if (sqr < nearestSqr)
            {
                nearestSqr = sqr;
                nearest = rb;
            }
        }

        if (nearest == null)
        {
            for (int i = 0; i < candidates.Count; i++)
            {
                Rigidbody rb = candidates[i];
                if (rb == null) continue;

                float sqr = (rb.worldCenterOfMass - transform.position).sqrMagnitude;
                if (sqr < nearestSqr)
                {
                    nearestSqr = sqr;
                    nearest = rb;
                }
            }
        }

        if (nearest == null)
        {
            Debug.Log("No grabbable rigidbody near " + name);
            return;
        }

        Grab(nearest);
    }

    private void Grab(Rigidbody rb)
    {
        heldBody = rb;
        heldOriginalParent = rb.transform.parent;
        heldOriginalKinematic = rb.isKinematic;
        heldOriginalGravity = rb.useGravity;
        heldOriginalCollisionMode = rb.collisionDetectionMode;
        heldOriginalInterpolation = rb.interpolation;

        rb.isKinematic = false;
        rb.useGravity = false;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        rb.interpolation = RigidbodyInterpolation.Interpolate;

        Debug.Log(name + " grabbed " + rb.name);
    }

    public void Release()
    {
        if (heldBody == null) return;

        heldBody.useGravity = heldOriginalGravity;
        heldBody.isKinematic = heldOriginalKinematic;
        heldBody.collisionDetectionMode = heldOriginalCollisionMode;
        heldBody.interpolation = heldOriginalInterpolation;

        Debug.Log(name + " released " + heldBody.name);
        heldBody = null;
    }

    public void FixedTick(float followSpeed, float rotateSpeed)
    {
        if (heldBody == null) return;

        Vector3 targetPos = transform.position;
        Quaternion targetRot = transform.rotation;

        Vector3 nextPos = Vector3.Lerp(heldBody.position, targetPos, Time.fixedDeltaTime * followSpeed);
        Quaternion nextRot = Quaternion.Slerp(heldBody.rotation, targetRot, Time.fixedDeltaTime * rotateSpeed);

        heldBody.MovePosition(nextPos);
        heldBody.MoveRotation(nextRot);
    }

    private void CleanupNullCandidates()
    {
        for (int i = candidates.Count - 1; i >= 0; i--)
        {
            if (candidates[i] == null)
                candidates.RemoveAt(i);
        }
    }
}