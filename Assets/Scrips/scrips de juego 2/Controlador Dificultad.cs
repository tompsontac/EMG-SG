using UnityEngine;
public class ControladorDeJuego : MonoBehaviour
{
    public InstanciadorAleatorio instanciador;

    void Update()
    {
        // Ejemplo de cómo cambiar la frecuencia de instancia al presionar una tecla
        if (Input.GetKeyDown(KeyCode.Space))
        {
            instanciador.ActualizarFrecuenciaDeInstancia(1f); // Cambiar la frecuencia de instancia a 1 segundo
        }
    }
}
