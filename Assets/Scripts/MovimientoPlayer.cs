
using UnityEngine;
using UnityEngine.InputSystem;

public class MovimientoPlayer : MonoBehaviour
{
    [SerializeField] private Animator animator;
    public float speed = 5f;
    public float speedWalk = 5f;
    public float speedRunning = 7.5f;

    public float mouseSensitivity = 0.15f;
    public Transform cameraPivot;
    public float minCameraAngle = -30f;
    public float maxCameraAngle = 60f;
    public float jumpFuerza = 300;

    private Vector2 movement;
    private Rigidbody rb;
    private float cameraYaw;
    private float cameraPitch;

    private bool tocandoSuelo = true;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        animator = GetComponentInChildren<Animator>();
        if (animator == null)
        {
            Debug.LogError("No se encontró ningún Animator");
        }

        speed = speedWalk;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        cameraYaw = transform.eulerAngles.y;
    }

    public void OnMovimiento(InputValue value)
    {
        movement = value.Get<Vector2>();

        if (movement != Vector2.zero) 
            animator.SetBool("Andando", true);
        else
            animator.SetBool("Andando", false);

    }
    public void OnJump(InputValue value)
    {
        if (tocandoSuelo)
        {
            rb.AddForce(0,jumpFuerza,0);
            animator.SetTrigger("Salto");
            tocandoSuelo = false;
        }
    }
    public void OnRun(InputValue value)
    {
        if (value.isPressed)
        {
            speed = speedRunning;
            Debug.Log("PEIO");
            animator.SetBool("Corriendo", true);
            animator.SetBool("Andando", false);

        }
        else
        {
            speed = speedWalk;
            Debug.Log("PEIONt");
            animator.SetBool("Corriendo", false);

        }
    }

    void Update()
    {
        if (Mouse.current == null) return;

        Vector2 mouseDelta = Mouse.current.delta.ReadValue();

        cameraYaw += mouseDelta.x * mouseSensitivity;
        cameraPitch -= mouseDelta.y * mouseSensitivity;
        cameraPitch = Mathf.Clamp(
            cameraPitch, minCameraAngle, maxCameraAngle
        );

        if (cameraPivot != null)
        {
            cameraPivot.rotation = Quaternion.Euler(
                cameraPitch, cameraYaw, 0f
            );
        }
    }

    void FixedUpdate()
    {
        Vector3 forward = Quaternion.Euler(0f, cameraYaw, 0f)
            * Vector3.forward;
        Vector3 right = Quaternion.Euler(0f, cameraYaw, 0f)
            * Vector3.right;

        Vector3 direction =
            forward * movement.y + right * movement.x;

        direction = Vector3.ClampMagnitude(direction, 1f);

        Vector3 velocity = rb.linearVelocity;
        velocity.x = direction.x * speed;
        velocity.z = direction.z * speed;
        rb.linearVelocity = velocity;


        if (direction.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);

            rb.MoveRotation(
                Quaternion.RotateTowards(
                    rb.rotation,
                    targetRotation,
                    540f * Time.fixedDeltaTime
                )
            );
        }

    }

    void OnApplicationFocus(bool hasFocus)
    {
        Cursor.lockState = hasFocus
            ? CursorLockMode.Locked
            : CursorLockMode.None;

        Cursor.visible = !hasFocus;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Suelo"))
        {
            tocandoSuelo = true;
            animator.SetTrigger("TocarSuelo");
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Suelo"))
        {
            tocandoSuelo = false;
        }
    }
}
