using UnityEngine;
using UnityEngine.Rendering;

public class Interactuar : MonoBehaviour
{
    public GameObject objetoInteractuable;
    public bool objetoDetectado = false;
    public Animator animator;
    public GameObject mano;
    public bool objetoCogido = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Interactuable"))
        {
            Debug.Log("Objeto interactuable detectado");
            objetoDetectado = true;
            objetoInteractuable = other.gameObject;
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Interactuable"))
        {
            Debug.Log("Objeto interactuable perdido");
            objetoDetectado = false;
        }
    }
    public void OnInteractuar()
    { 
        if (objetoDetectado)
        {
            Debug.Log("Interacción con el objeto");
            objetoDetectado = false;
            // Aquí puedes agregar la lógica para interactuar con el objeto
            objetoInteractuable.GetComponent<Rigidbody>().isKinematic = true; // Desactiva la física del objeto
            objetoInteractuable.GetComponent<Collider>().enabled = false; // Desactiva el collider del objeto
            objetoInteractuable.GetComponent<SphereCollider>().enabled = false; // Desactiva el collider del objeto

            objetoInteractuable.transform.position = mano.transform.position; // Mueve el objeto frente al jugador
            objetoInteractuable.transform.SetParent(mano.transform); // Hace que el objeto sea hijo del jugador
            objetoCogido = true;
            animator.SetTrigger("Coger");
            animator.SetBool("ObjetoCogido", true);
        }
        else if (objetoInteractuable != null && objetoCogido)
        {
            Debug.Log("Soltar objeto");
            objetoCogido = false;
            // Aquí puedes agregar la lógica para soltar el objeto
            objetoInteractuable.GetComponent<Rigidbody>().isKinematic = false; // Activa la física del objeto
            objetoInteractuable.GetComponent<Collider>().enabled = true; // Activa el collider del objeto
            objetoInteractuable.GetComponent<SphereCollider>().enabled = true; // Activa el collider del objeto
            objetoInteractuable.transform.SetParent(null); // Hace que el objeto deje de ser hijo del jugador
            animator.SetBool("ObjetoCogido", false);
        }
    }
    public void OnText()
    { 
        Debug.Log("Text");
        if (objetoCogido)
        {
            Debug.Log("Textiando");
            animator.SetTrigger("Text");
        }
    }
}
