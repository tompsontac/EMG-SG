using UnityEngine;

public class InstanciadorAleatorio : MonoBehaviour
{
    // Prefabs a instanciar
    public GameObject prefab1;
    public GameObject prefab2;

    // Frecuencia de instancia inicial (en segundos)
    public float frecuenciaDeInstanciaInicial = 2f;

    // Posiciones donde se instanciarán los prefabs
    public Transform posicion1;
    public Transform posicion2;

    // Variable para almacenar la frecuencia de instancia actual
    private float frecuenciaDeInstanciaActual;

    void Start()
    {
        // Establecer la frecuencia de instancia actual como la frecuencia inicial
        frecuenciaDeInstanciaActual = frecuenciaDeInstanciaInicial;

        // Llamar al método InstanciarPrefab repetidamente con la frecuencia especificada
        InvokeRepeating("InstanciarPrefab", 0f, frecuenciaDeInstanciaActual);
    }

    void InstanciarPrefab()
    {
        // Calcular un prefab y una posición aleatoria
        if (Random.Range(0, 2) == 0)
        {
            // Instanciar prefab1 en posicion1
            Instantiate(prefab1, posicion1.position, Quaternion.identity);
        }
        else
        {
            // Instanciar prefab2 en posicion2
            Instantiate(prefab2, posicion2.position, Quaternion.identity);
        }
    }

    // Método para actualizar dinámicamente la frecuencia de instancia
    public void ActualizarFrecuenciaDeInstancia(float nuevaFrecuencia)
    {
        // Cancelar la repetición actual
        CancelInvoke("InstanciarPrefab");

        // Actualizar la frecuencia de instancia actual
        frecuenciaDeInstanciaActual = nuevaFrecuencia;

        // Reanudar la repetición con la nueva frecuencia
        InvokeRepeating("InstanciarPrefab", 0f, frecuenciaDeInstanciaActual);
    }
}
