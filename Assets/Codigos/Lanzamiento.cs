using UnityEngine;

public class LanzamientoIdaVuelta : MonoBehaviour
{
    public Transform puntoA;
    public Transform puntoB;
    public float velocidad = 10f;
    
    private Transform destino;
    private bool moviendo = false;
    
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && !moviendo)
        {
            destino = puntoB;
            moviendo = true;
        }
        
        if (moviendo)
        {
            transform.position = Vector3.MoveTowards(
                transform.position, destino.position, 
                velocidad * Time.deltaTime);
            
            if (transform.position == destino.position)
            {
                if (destino == puntoB)
                {
                    destino = puntoA;
                }
                else
                {
                    moviendo = false;
                }
            }
        }
    }
}