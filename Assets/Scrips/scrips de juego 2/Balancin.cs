using UnityEngine;

public class Balancin : MonoBehaviour
{
    // Velocidad de rotación del balancín
    public float velocidadRotacion = 50f;

    // Update is called once per frame
    void Update()
    {
        // Si se presiona la tecla 'a', rotar en una dirección
        if (Input.GetKey(KeyCode.A))
        {
            Rotar(-1); // Rotar en dirección contraria a las manecillas del reloj
        }
        // Si se presiona la tecla 'd', rotar en la otra dirección
        else if (Input.GetKey(KeyCode.D))
        {
            Rotar(1); // Rotar en dirección de las manecillas del reloj
        }
    }

    // Método para rotar el balancín en una dirección específica
    void Rotar(int direccion)
    {
        // Calcular el ángulo de rotación
        float rotacion = velocidadRotacion * direccion * Time.deltaTime;

        // Aplicar la rotación al balancín
        transform.Rotate(0f, 0f, rotacion);
    }
}


