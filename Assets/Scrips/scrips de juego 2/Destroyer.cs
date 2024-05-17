using JetBrains.Annotations;
using UnityEngine;

public class DestruirEnContacto : MonoBehaviour
{
    // Método llamado cuando otro Collider2D entra en contacto con este Collider2D (trigger)
public int contador=0;

    void OnTriggerEnter2D(Collider2D other)
    {
        // Verificar si el otro Collider2D es la barrera invisible

        
            // Destruir el objeto
            Destroy(other.gameObject);
    }
}
