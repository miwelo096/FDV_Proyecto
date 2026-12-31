using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class EnemigoGuardado
{
    public string escena;
    public string nombre;
    public Vector3 posicion;
    public float rotacion;
}

[Serializable]
public class ClaseSave
{
    // Datos de guardado
    public string saveId;
    public string saveName;
    public string sceneName;
    public string date;

    // Datos del jugador que se guardan
    public Vector3 playerPosicion;
    public int playerVidas;
    public int playerEstado;
    public bool sorpresaAbierta;
    public bool aireReparado;
    public bool dracoResuelto;
    public bool triquiResuelto;
    public int fallosTriqui;
    public bool solucionesObtenidas;
    public bool puertaLogicaAbierta;
    public bool puertaVestibuloAbierta;
    public bool consultaIniciada;
    public bool eduroamConectado;
    public bool vpnConectado;


    // Inventario
    public List<string> inventarioItems = new List<string>();

    // Monedas (DRACoin, AIRECoin...). Se guardan aparte porque no ocupan hueco.
    public List<string> monedas = new List<string>();

    // Objetos recogidos
    public List<string> objetosRecogidos = new List<string>();

    // Puertas abiertas de todas las plantas ("Escena/NombrePuerta")
    public List<string> puertasAbiertas = new List<string>();

    // Posiciones de los enemigos de cada planta
    public List<EnemigoGuardado> enemigos = new List<EnemigoGuardado>();

}
