using UnityEngine;

public class CrecimientoY : MonoBehaviour
{
    public KeyCode teclaCrecimiento;
    public float velocidadCrecimiento = 1.0f;
    public float alturaMaxima = 5.0f;
    private Vector3 escalaOriginal;

    public WsClient wsClient;

    public string Mensaje;
    public string ejecutar;
    void Start()
    {
        // Guardamos la escala original del objeto
        escalaOriginal = transform.localScale;
    }

    void Update()
    {
        Mensaje=wsClient.Mensaje;
        // Si la tecla asignada está siendo presionada
        if (Input.GetKey(teclaCrecimiento) || (ejecutar==Mensaje))
        {
            // Aumentamos la escala en Y
            transform.localScale += Vector3.up * velocidadCrecimiento * Time.deltaTime;

            // Limitamos la altura máxima
            if (transform.localScale.y > alturaMaxima)
            {
                transform.localScale = new Vector3(transform.localScale.x, alturaMaxima, transform.localScale.z);
            }
        }
        else
        {
            // Restauramos la escala original
            transform.localScale = escalaOriginal;
        }
    }
}
