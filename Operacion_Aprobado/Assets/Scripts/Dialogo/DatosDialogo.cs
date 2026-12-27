using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Conversacion", menuName = "Operacion Aprobado/Dialogo/Conversacion")]
public class DatosDialogo : ScriptableObject
{
    public string hablante;
    public List<LineaDialogo> lineas = new List<LineaDialogo>();
}
