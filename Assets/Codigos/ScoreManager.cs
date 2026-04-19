using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;
    
    [Header("UI")]
    public TextMeshProUGUI textoPuntaje;
    public TextMeshProUGUI textoRecord;
    
    private int puntajeActual = 0;
    private int record = 0;
    
    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }
    
    void Start()
    {
        CargarRecord();
        ActualizarUI();
    }
    
    public void SumarPuntos(int puntos)
    {
        puntajeActual += puntos;
        ActualizarUI();
    }
    
    public void TerminarYReiniciar()
    {
        if (puntajeActual > record)
        {
            record = puntajeActual;
            GuardarRecord();
            Debug.Log($"{record}");
        }
        
        puntajeActual = 0;
        ActualizarUI();
        
        Debug.Log($"{record}");
    }
    
    void ActualizarUI()
    {
        if (textoPuntaje != null)
            textoPuntaje.text = $"{puntajeActual}";
        
        if (textoRecord != null)
            textoRecord.text = $"{record}";
    }
    
    void CargarRecord()
    {
        record = PlayerPrefs.GetInt("RecordPinball", 0);
    }
    
    void GuardarRecord()
    {
        PlayerPrefs.SetInt("RecordPinball", record);
        PlayerPrefs.Save();
    }
}