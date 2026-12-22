
using UnityEngine;

public class Interactuar : MonoBehaviour
{
    public GameObject objetoInteractuable;
    public bool objetoDetectado = false;
    public Animator animator;
    public GameObject mano;
    public bool objetoCogido = false;

    void Start()
    {
    }

    void Update()
    {
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Interactuable") && !objetoCogido)
        {
            Debug.Log("Objeto interactuable detectado");
            objetoDetectado = true;
            objetoInteractuable = other.gameObject;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject == objetoInteractuable && !objetoCogido)
        {
            Debug.Log("Objeto interactuable perdido");
            objetoDetectado = false;
            objetoInteractuable = null;
        }
    }

    public void OnInteractuar()
    {
        if (objetoDetectado && !objetoCogido)
        {
            if (animator == null)
            {
                Debug.LogError("Falta asignar el Animator");
                return;
            }

            Debug.Log("Iniciando animacion de recogida");
            objetoDetectado = false;
            animator.SetTrigger("Coger");
        }
        else if (objetoInteractuable != null && objetoCogido)
        {
            Debug.Log("Soltar objeto");

            objetoCogido = false;

            Rigidbody rb = objetoInteractuable.GetComponent<Rigidbody>();

            if (rb != null)
            {
                rb.isKinematic = false;
            }

            foreach (Collider col in objetoInteractuable.GetComponentsInChildren<Collider>())
            {
                col.enabled = true;
            }

            objetoInteractuable.transform.SetParent(null);

            if (animator != null)
            {
                animator.SetBool("ObjetoCogido", false);
            }
        }
    }

    public void RecogerTabletEnMano()
    {
        if (objetoInteractuable == null || objetoCogido)
        {
            Debug.LogWarning("No hay tablet disponible para recoger");
            return;
        }

        if (mano == null)
        {
            Debug.LogError("Falta asignar Mano en el Inspector");
            return;
        }

        Debug.Log("Evento de recogida ejecutado");

        Rigidbody rb = objetoInteractuable.GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.isKinematic = true;
        }

        foreach (Collider col in objetoInteractuable.GetComponentsInChildren<Collider>())
        {
            col.enabled = false;
        }

        objetoInteractuable.transform.SetParent(mano.transform);
        objetoInteractuable.transform.localPosition = Vector3.zero;
        objetoInteractuable.transform.localRotation = Quaternion.identity;

        objetoCogido = true;

        if (animator != null)
        {
            animator.SetBool("ObjetoCogido", true);
        }
    }

    public void OnText()
    {
        Debug.Log("Text");

        if (objetoCogido && animator != null)
        {
            Debug.Log("Consultando tablet");
            animator.SetTrigger("Text");
        }
    }
}
