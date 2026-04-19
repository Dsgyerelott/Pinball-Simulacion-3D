using UnityEngine;

public class Nitro : MonoBehaviour
{
    public string tagPelota = "Pelota";
    public float multiplicador = 2f;
    
    void OnTriggerEnter(Collider other)
    {
        Debug.Log("Algo entró al trigger: " + 
        other.gameObject.name);
        
        if (other.CompareTag(tagPelota))
        {
            Debug.Log("Activando Nitro");
            Rigidbody rb = other.GetComponent<Rigidbody>();
            if (rb != null)
            {
                Vector3 direccion = rb.linearVelocity.
                normalized;
                float nuevaVelocidad = rb.linearVelocity.
                magnitude * multiplicador;
                rb.linearVelocity = direccion * nuevaVelocidad;
            }
        }
    }
}