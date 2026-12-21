
using UnityEngine;
using UnityEngine.InputSystem;

public class Trepador : MonoBehaviour
{
    public bool trepando = false;
    public GameObject trepado;
    public float velocidadTrepar = 2f;
    public Animator animator;

    private Rigidbody rb;
    private Vector2 movimiento;
    private Vector3 normalPared;


    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Recibe el movimiento del Input System
    public void OnMovimiento(InputValue value)
    {
        movimiento = value.Get<Vector2>();
    }


    private void OnCollisionEnter(Collision collision)
    {
        if (!collision.gameObject.CompareTag("Trepable"))
            return;

        for (int i = 0; i < collision.contactCount; i++)
        {
            ContactPoint contacto = collision.GetContact(i);

            // Detecta los lados verticales, no la parte superior
            if (Mathf.Abs(contacto.normal.y) < 0.3f)
            {
                Debug.Log("Pared trepable detectada: " + collision.gameObject.name);

                trepado = collision.gameObject;
                normalPared = contacto.normal;
                return;
            }
        }
    }


    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject == trepado && !trepando)
        {
            Debug.Log("Ya no puedes trepar");

            trepado = null;
        }
    }

    public void OnTrepar()
    {
        if (trepando)
        {
            Debug.Log("Soltando objeto trepable");
            trepando = false;
            rb.useGravity = true;
            trepado = null;
            animator.SetBool("Trepando", false);
        }
        else if (trepado != null)
        {
            Debug.Log("Trepando objeto");
            trepando = true;
            rb.useGravity = false;
            rb.linearVelocity = Vector3.zero;
            animator.SetBool("Trepando", true);
        }
    }

    private void FixedUpdate()
    {
        if (!trepando || trepado == null)
            return;

        // Dirección horizontal paralela a la pared
        Vector3 derecha = Vector3.Cross(Vector3.up, normalPared).normalized;

        // Moverse a los lados y hacia arriba o abajo
        Vector3 velocidad =
            derecha * movimiento.x * velocidadTrepar +
            Vector3.up * movimiento.y * velocidadTrepar;

        rb.linearVelocity = velocidad;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Dominada"))
        {
            if (trepando)
            {
                Debug.Log("Dominada detectada");

                animator.SetTrigger("Dominada");
                transform.position += Vector3.up * 2f;

                trepando = false;
                rb.useGravity = true;
                trepado = null;
                animator.SetBool("Trepando", false);
            }
        }
    }
    public void RecibirMovimiento(Vector2 valor)
    {
        movimiento = valor;
    }




    public void MoverAlTrepar(Vector2 movimiento)
    {
        if (!trepando || trepado == null)
            return;

        Vector3 derecha =
            Vector3.Cross(normalPared, Vector3.up).normalized;

        float movimientoLateral = movimiento.x;

        if (Mathf.Abs(movimientoLateral) > 0.01f)
        {
            Vector3 direccionLateral =
                derecha * Mathf.Sign(movimientoLateral);

            Vector3 origen =
                transform.position + Vector3.up * 0.5f;

            // Comprueba si hay pared en la dirección del movimiento
            bool hayPared = Physics.Raycast(
                origen,
                -normalPared,
                1.5f,
                Physics.DefaultRaycastLayers,
                QueryTriggerInteraction.Ignore
            );

            if (!hayPared)
                movimientoLateral = 0f;
        }

        Vector3 velocidad =
            derecha * movimientoLateral * velocidadTrepar +
            Vector3.up * movimiento.y * velocidadTrepar;

        rb.linearVelocity = velocidad;
    }




}
