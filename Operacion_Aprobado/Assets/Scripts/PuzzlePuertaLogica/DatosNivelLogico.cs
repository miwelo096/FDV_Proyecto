using System.Collections.Generic;
using UnityEngine;

public enum TipoNodo { FuenteEnergia, Interruptor, AND, OR, XOR, NAND, NOR, NXOR, Cerradura }

[System.Serializable]
public class ConfigNodoRejilla
{
    public Vector2Int posicionRejilla;
    public TipoNodo tipoNodo;
    public bool estadoInicial;
    public bool estaBloqueado;
    public List<Vector2Int> coordenadasEntrada = new List<Vector2Int>();
}

[CreateAssetMenu(fileName = "Nivel_01", menuName = "PuzleLogico/DatosNivel")]
public class DatosNivelLogico : ScriptableObject
{
    public List<ConfigNodoRejilla> nodos = new List<ConfigNodoRejilla>();
    public List<TipoNodo> chipsDisponibles = new List<TipoNodo>();
}

