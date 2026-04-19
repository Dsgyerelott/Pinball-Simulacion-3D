using UnityEngine;

public class TriggerSimple : MonoBehaviour
{
    public string tagDetectar = "Pelota";
    public GameObject prefabACrear;
    public Transform puntoRespawn;
    
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(tagDetectar))
        {
            if (ScoreManager.Instance != null)
            {
                ScoreManager.Instance.TerminarYReiniciar();
            }
            
            Destroy(other.gameObject);
            
            if (prefabACrear != null && puntoRespawn != null)
            {
                Instantiate(prefabACrear, puntoRespawn.
                position, puntoRespawn.rotation);
            }
        }
    }
}