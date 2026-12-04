using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class WarehouseRobotController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    public float turnSpeed = 120f;

    [Header("Status (Read Only)")]
    public bool isMoving;

    private Rigidbody rb;
    private float moveInput;
    private float turnInput;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // WASD / Arrow Keys input (baad mein yahin VR / UDP input bhi link hoga)
        moveInput = Input.GetAxisRaw("Vertical");
        turnInput = Input.GetAxisRaw("Horizontal");

        isMoving = Mathf.Abs(moveInput) > 0.01f || Mathf.Abs(turnInput) > 0.01f;
    }

    void FixedUpdate()
    {
        // Aage / Peeche movement (FixedUpdate mein taake wall collision par jitter na ho)
        Vector3 forwardMove = transform.forward * moveInput * moveSpeed * Time.fixedDeltaTime;
        rb.MovePosition(rb.position + forwardMove);

        // Left / Right turning
        float turnAngle = turnInput * turnSpeed * Time.fixedDeltaTime;
        Quaternion turnRotation = Quaternion.Euler(0f, turnAngle, 0f);
        rb.MoveRotation(rb.rotation * turnRotation);
    }
}
