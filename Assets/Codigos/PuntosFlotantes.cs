using UnityEngine;

public class PuntosFlotantes : MonoBehaviour
{
    public int puntos = 50;
    public float tiempoReactivacion = 2f;
    public AudioClip sonidoRecoger;
    
    private MeshRenderer meshRenderer;
    private Collider objetoCollider;
    private AudioSource audioSource;
    private bool activo = true;
    
    void Start()
    {
        meshRenderer = GetComponent<MeshRenderer>();
        objetoCollider = GetComponent<Collider>();
        audioSource = GetComponent<AudioSource>();
        
        if (audioSource == null)
            audioSource = gameObject.
            AddComponent<AudioSource>();
    }
    
    void OnTriggerEnter(Collider other)
    {
        if (activo && other.CompareTag("Pelota"))
        {
            if (ScoreManager.Instance != null)
                ScoreManager.Instance.SumarPuntos(puntos);
            
            if (sonidoRecoger != null)
                audioSource.PlayOneShot(sonidoRecoger);
            
            activo = false;
            objetoCollider.enabled = false;
            
            if (meshRenderer != null)
                meshRenderer.enabled = false;
            
            Invoke("Reactivar", tiempoReactivacion);
        }
    }
    
    void Reactivar()
    {
        activo = true;
        objetoCollider.enabled = true;
        
        if (meshRenderer != null)
            meshRenderer.enabled = true;
    }
}