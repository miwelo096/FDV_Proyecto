using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "Movil", menuName = "Scriptable Objects/Movil")]
public class ObjetoMovil : Objeto
{
    public bool PuedeUsarse(Inventario inventario)
    {
        if (GameManager.InPuzzle) return false;
        if (!GameManager.eduroamConectado) return true;
        return !GameManager.vpnConectado && inventario != null &&
            inventario.gameObject.scene.name == Constantes.ESCENAPARADA;
    }

    void OnEnable()
    {
        if (opcionesDisponibles == null)
        {
            opcionesDisponibles = new List<string>();
        }

        if (!opcionesDisponibles.Contains("Usar"))
        {
            opcionesDisponibles.Insert(0, "Usar");
        }

        if (opcionesDisponibles.Contains("Soltar"))
        {
            opcionesDisponibles.Remove("Soltar");
        }
        // if (!opcionesDisponibles.Contains("Soltar"))
        // {
        //     opcionesDisponibles.Add("Soltar");
        // }
    }

    /// <summary>
    /// Ejecuta la acción en el objeto obtenida por opción.
    /// </summary>
    /// 
    /// <param name="opcion">Nombre de la acción a ejecutar</param>
    /// <param name="inventario">Inventario del jugador</param>
    public override void EjecutarAccionObjeto(string opcion, Inventario inventario)
    {
        switch (opcion)
        {
            case "Usar":
                if (!PuedeUsarse(inventario)) return;
                var parada = Object.FindAnyObjectByType<ParadaAutobus>();
                if (parada != null) parada.UsarMovil();
                else if (!GameManager.eduroamConectado) GameManager.EntrarPuzzle(Constantes.ESCENAEDUROAM);
                break;
            default:
                // base.EjecutarAccionObjeto(opcion, inventario);
                break;
        }
    }
}