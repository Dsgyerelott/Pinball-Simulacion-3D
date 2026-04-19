using UnityEngine;

public class LanzamientoInicial : MonoBehaviour
{
    public string tagLanzador = "ZonaLanzamiento";
    public Vector3 direccion = new Vector3(0, 2, 5);
    public float fuerza = 600f;
    
    private Rigidbody rb;
    private bool enZonaLanzamiento = false;
    private bool lanzado = false;
    
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }
    
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && 
        enZonaLanzamiento && !lanzado)
        {
            rb.constraints = RigidbodyConstraints.
            FreezeRotation;
            rb.AddForce(direccion.normalized * fuerza, 
            ForceMode.Impulse);
            lanzado = true;
            Invoke("Descongelar", 0.3f);
        }
    }
    
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(tagLanzador))
        {
            enZonaLanzamiento = true;
        }
    }
    
    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag(tagLanzador))
        {
            enZonaLanzamiento = false;
        }
    }
    
    void Descongelar()
    {
        rb.constraints = RigidbodyConstraints.None;
    }
}