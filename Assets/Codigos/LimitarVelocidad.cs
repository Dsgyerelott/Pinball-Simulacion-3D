using UnityEngine;

public class LimitarVelocidad : MonoBehaviour
{
    public float velocidadMaxima = 20f;
    private Rigidbody rb;
    
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }
    
    void FixedUpdate()
    {
        if (rb.linearVelocity.magnitude > velocidadMaxima)
        {
            rb.linearVelocity = rb.linearVelocity.
            normalized * velocidadMaxima;
        }
    }
}