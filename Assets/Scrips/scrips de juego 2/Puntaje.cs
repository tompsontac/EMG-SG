using UnityEngine;
using TMPro;

public class ContadorDePuntaje : MonoBehaviour
{
    // Referencia al TextMeshProUGUI donde se mostrará el puntaje
    public TextMeshProUGUI textoPuntaje;

    // Variable para almacenar el puntaje
    private int puntaje;
    public string etiqueta;
    void Start()
    {
        // Inicializar el puntaje a 0
        puntaje = 0;

        // Actualizar el texto del puntaje
        ActualizarTextoPuntaje();
    }

    // Método llamado cuando otro Collider2D entra en el trigger
    void OnTriggerEnter2D(Collider2D other)
    {
        // Verificar si el objeto que entró en el trigger tiene el tag específico
        if (other.CompareTag(etiqueta))
        {
            // Incrementar el puntaje en 1
            IncrementarPuntaje(1);
        }
    }

    // Método para incrementar el puntaje
    private void IncrementarPuntaje(int puntos)
    {
        puntaje += puntos;
        ActualizarTextoPuntaje();
    }

    // Método para actualizar el texto del puntaje
    private void ActualizarTextoPuntaje()
    {

        textoPuntaje.text = "Puntaje: " + puntaje.ToString();
    }
}