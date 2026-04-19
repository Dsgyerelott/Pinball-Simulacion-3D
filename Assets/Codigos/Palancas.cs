using UnityEngine;

public class Palancas : MonoBehaviour
{
    public KeyCode tecla = KeyCode.LeftArrow;
    public Transform pivote;
    public float anguloReposo = 0f;
    public float anguloActivado = -45f;
    public float velocidadMovimiento = 300f;
    
    private Quaternion rotacionReposo;
    private Quaternion rotacionActivado;
    
    void Start()
    {
        if (pivote == null)
        {
            return;
        }
        
        rotacionReposo = Quaternion.Euler(0, anguloReposo, 0);
        rotacionActivado = Quaternion.Euler(0, anguloActivado, 0);
        pivote.localRotation = rotacionReposo;
    }
    
    void Update()
    {
        if (pivote == null) return;
        
        if (Input.GetKey(tecla))
        {
            pivote.localRotation = Quaternion.RotateTowards(pivote.localRotation,
             rotacionActivado, velocidadMovimiento * Time.deltaTime);
        }
        else
        {
            pivote.localRotation = Quaternion.RotateTowards(pivote.localRotation, 
            rotacionReposo, velocidadMovimiento * Time.deltaTime);
        }
    }
}