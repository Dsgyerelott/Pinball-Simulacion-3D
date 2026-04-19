using UnityEngine;

public class MesaHielo : MonoBehaviour
{
    public float friccionReducida = 0.95f;
    
    void OnCollisionStay(Collision collision)
    {
        if (collision.gameObject.CompareTag("Pelota"))
        {
            Rigidbody rb = collision.gameObject.GetComponent<Rigidbody>();
            
            if (rb.linearVelocity.magnitude > 0.5f)
            {
                rb.linearVelocity *= friccionReducida;
            }
        }
    }
}