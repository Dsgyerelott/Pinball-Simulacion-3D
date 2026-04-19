using UnityEngine;

public class BumperRefuerzo : MonoBehaviour
{
    public float fuerzaAdicional = 500f;
    public int puntos = 100;
    public AudioClip sonidoBumper;
    
    private AudioSource audioSource;
    
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.
            AddComponent<AudioSource>();
    }
    
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Pelota"))
        {
            Rigidbody rb = collision.gameObject.
            GetComponent<Rigidbody>();
            
            Vector3 direccion = (collision.transform.position - transform.position).normalized;
            rb.AddForce(direccion * fuerzaAdicional, ForceMode.Impulse);
            
            if (sonidoBumper != null)
                audioSource.PlayOneShot(sonidoBumper);
            
            if (ScoreManager.Instance != null)
                ScoreManager.Instance.SumarPuntos(puntos);
            
            Debug.Log($"Bumper golpeado +{puntos}");
        }
    }
}