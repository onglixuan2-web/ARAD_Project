using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PacManJoystickMovement : MonoBehaviour
{
    [Header("Input")]
    [SerializeField] private InputActionReference moveAction;

    [Header("Movement")]
    [SerializeField] private Transform mazeRoot;
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float turnSpeed = 12f;

    [Header("Joystick Error!")]
    public bool invertControls = false;

    private Rigidbody rb;
    private Camera arCamera;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        arCamera = Camera.main;

        if (mazeRoot == null)
            mazeRoot = transform.parent;
    }

    private void OnEnable()
    {
        if (moveAction != null && moveAction.action != null && !moveAction.action.enabled)
            moveAction.action.Enable();
    }

    private void FixedUpdate()
    {
        if (moveAction == null || moveAction.action == null || arCamera == null)
            return;

        Vector2 input = Vector2.ClampMagnitude(moveAction.action.ReadValue<Vector2>(), 1f);
        if (invertControls)
            input = -input;

        Vector3 boardUp = mazeRoot != null ? mazeRoot.up : Vector3.up;
        float scaleFactor = mazeRoot != null ? Mathf.Abs(mazeRoot.lossyScale.x) : 1f;

        Vector3 camForward = Vector3.ProjectOnPlane(arCamera.transform.forward, boardUp);
        if (camForward.sqrMagnitude < 0.001f)
            camForward = Vector3.ProjectOnPlane(arCamera.transform.up, boardUp);
        camForward.Normalize();

        Vector3 camRight = Vector3.Cross(boardUp, camForward).normalized;
        Vector3 moveDir = Vector3.ClampMagnitude(camForward * input.y + camRight * input.x, 1f);

        // Unity 6 uses linearVelocity (formerly velocity)
        rb.linearVelocity = moveDir * (moveSpeed * scaleFactor);

        if (moveDir.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveDir, boardUp);
            rb.MoveRotation(Quaternion.Slerp(rb.rotation, targetRotation, turnSpeed * Time.fixedDeltaTime));
        }
    }
}