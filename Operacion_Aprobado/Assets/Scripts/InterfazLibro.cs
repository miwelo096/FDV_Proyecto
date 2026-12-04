using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System;


public class InterfazLibro : MonoBehaviour
{
    [SerializeField] private Transform contenidoHojaIzquierda;
    [SerializeField] private Transform contenidoHojaDerecha;
    [SerializeField] private TextMeshProUGUI numeroPaginaIzq;
    [SerializeField] private TextMeshProUGUI numeroPaginaDer;

    private int paginaActual;
    private ObjetoCuaderno cuadernoActual;

    public static event Action OnCloseLibro;



    void Awake()
    {
        GameAsserts.IsValidReference(contenidoHojaIzquierda, $"contenidoHojaIzquierda ({name})");
        GameAsserts.IsValidReference(contenidoHojaDerecha, $"contenidoHojaDerecha ({name})");
    }



    public void AbrirLibro(ObjetoCuaderno cuaderno)
    {
        cuadernoActual = cuaderno;
        paginaActual = 0;
        ActualizarPaginas();
    }


    public void OnClickPaginaAnterior()
    {
        if (cuadernoActual == null) return;

        paginaActual -= 2;
        if (paginaActual < 0)
            paginaActual = 0;
        ActualizarPaginas();
    }

    public void OnClickPaginaSiguiente()
    {
        if (cuadernoActual == null) return;

        paginaActual += 2;
        if (paginaActual >= cuadernoActual.PaginasTotales)
            paginaActual -= 2;
        ActualizarPaginas();
    }


    public void OnClickSalir()
    {
        OnCloseLibro?.Invoke();
    }


    void ActualizarPaginas()
    {
        if (cuadernoActual == null) return;

        string textoIzq = cuadernoActual.ObtenerTexto(paginaActual);
        string textoDer = cuadernoActual.ObtenerTexto(paginaActual + 1);

        AñadirTexto(contenidoHojaIzquierda, textoIzq);
        AñadirTexto(contenidoHojaDerecha, textoDer);

        ActualizarNumeroPagina(numeroPaginaIzq, paginaActual+1);
        ActualizarNumeroPagina(numeroPaginaDer, paginaActual+2);
    }

    void AñadirTexto(Transform pagina, string texto)
    {
        var textoUI = pagina.GetComponentInChildren<TextMeshProUGUI>();

        if (textoUI != null)
        {
            if (texto != null) {
                textoUI.text = texto;
            }
            else
            {
                textoUI.text = "";
            } 
        }
    }


    void ActualizarNumeroPagina(TextMeshProUGUI texto, int pagina)
    {
        if (texto != null)
        {
            texto.text = "" + pagina;
        }
        else
        {
            texto.text = "";
        }
    }
}
