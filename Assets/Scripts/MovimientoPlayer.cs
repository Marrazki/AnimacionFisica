
using UnityEngine;
using UnityEngine.InputSystem;

public class MovimientoPlayer : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private TabletRigController tabletRigController;

    public float speed = 5f;
    public float speedWalk = 5f;
    public float speedRunning = 7.5f;

    public float mouseSensitivity = 0.15f;
    public Transform cameraPivot;
    public float minCameraAngle = -30f;
    public float maxCameraAngle = 60f;
    public float jumpFuerza = 3f;

    private Vector2 movement;
    private Rigidbody rb;
    private float cameraYaw;
    private float cameraPitch;

    private bool tocandoSuelo = true;
    private Trepador trepador;

    void Start()
    {
        if (tabletRigController == null)
            tabletRigController = GetComponent<TabletRigController>();

        rb = GetComponent<Rigidbody>();
        trepador = GetComponent<Trepador>();
        animator = GetComponentInChildren<Animator>();

        if (animator == null)
            Debug.LogError("No se encontró ningún Animator");

        speed = speedWalk;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        cameraYaw = transform.eulerAngles.y;
    }

    public void OnMovimiento(InputValue value)
    {
        movement = value.Get<Vector2>();

        if (tabletRigController != null)
            tabletRigController.SetMoviendose(movement != Vector2.zero);

        if (animator != null)
            animator.SetBool("Andando", movement != Vector2.zero);

        movement = value.Get<Vector2>();

        if (trepador != null)
            trepador.RecibirMovimiento(movement);
    }

    public void OnJump(InputValue value)
    {
        Debug.Log(tocandoSuelo);
        Debug.Log("PEIO1");
        if (value.isPressed && tocandoSuelo && !trepador.trepando)
        {
            Debug.Log("PEIO");

            rb.AddForce(Vector3.up * jumpFuerza, ForceMode.Impulse);
            animator.SetTrigger("Salto");
            tocandoSuelo = false;
        }
    }

    public void OnRun(InputValue value)
    {
        if (value.isPressed)
        {
            speed = speedRunning;
            animator.SetBool("Corriendo", true);
            animator.SetBool("Andando", false);
        }
        else
        {
            speed = speedWalk;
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
        if (trepador != null && trepador.trepando)
        {
            // Movimiento controlado por Trepador
            trepador.MoverAlTrepar(movement);
            return;
        }

        // Movimiento normal
        Vector3 forward = Quaternion.Euler(0f, cameraYaw, 0f)
            * Vector3.forward;
        Vector3 right = Quaternion.Euler(0f, cameraYaw, 0f)
            * Vector3.right;

        Vector3 direction =
            forward * movement.y + right * movement.x;

        direction = Vector3.ClampMagnitude(direction, 1f);

        Vector3 normalVelocity = rb.linearVelocity;
        normalVelocity.x = direction.x * speed;
        normalVelocity.z = direction.z * speed;

        rb.linearVelocity = normalVelocity;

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


    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Suelo") || collision.gameObject.CompareTag("Trepable"))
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

    void OnApplicationFocus(bool hasFocus)
    {
        Cursor.lockState = hasFocus
            ? CursorLockMode.Locked
            : CursorLockMode.None;

        Cursor.visible = !hasFocus;
    }
}
