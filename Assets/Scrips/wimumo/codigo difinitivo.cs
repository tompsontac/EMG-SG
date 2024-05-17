using UnityEngine;
using WebSocketSharp;
using System;
public class WsClient : MonoBehaviour
{
    WebSocket ws;
    double  datos;
    public  float filtroDer;
    public  float filtroIzq;
    public  string Mensaje;
    private void Start()
    {
        ws = new WebSocket("ws://localhost");
        //ws = new WebSocketServer(4560);
        //ws = new WebSocket(System.Net.IPAddress.Any, 4560);
        //ws.Start();
        ws.Connect();
        
    }
private void FixedUpdate()
    {

        ws.OnMessage += (sender, e) =>
        {
            //Debug.Log("Message Received from "+((WebSocket)sender).Url+", Data : "+e.Data);
            string aux;
            aux=e.Data;
            
            datos=Convert.ToDouble(aux);

           Debug.Log(datos);
        };
        if ((datos >1) & (datos<2) & (datos >filtroDer))
        {
            Mensaje="derecha";
            Debug.Log("mano derecha");
            
        }

        if ((datos >2) & (datos<3) & (datos >filtroIzq))
        {
            Mensaje="izquierda";
            Debug.Log("mano izquierda");
            
        }
        //Debug.Log(Type(e.Data));  
        datos = 0;
    }
}

