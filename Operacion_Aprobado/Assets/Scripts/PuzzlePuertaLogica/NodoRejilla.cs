using System;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer), typeof(BoxCollider2D), typeof(DibujantePuertaVectorial))]
public class NodoRejilla : MonoBehaviour
{
    public ConfigNodoRejilla Configuracion { get; private set; }
    public bool EstadoActual { get; private set; }
    public event Action<bool> AlCambiarEstado;

    private List<NodoRejilla> entradas = new List<NodoRejilla>();
    private GestorPuzleRejilla gestor;
    private bool evaluando;

    private SpriteRenderer renderizadorCuerpo;
    private DibujantePuertaVectorial dibujanteVectorial;

    private void Awake()
    {
        renderizadorCuerpo = GetComponent<SpriteRenderer>();
        dibujanteVectorial = GetComponent<DibujantePuertaVectorial>();
    }

    public void Inicializar(ConfigNodoRejilla config, GestorPuzleRejilla gestorPuzle, Material matLinea = null)
    {
        Configuracion = config;
        gestor = gestorPuzle;
        EstadoActual = config.estadoInicial;

        dibujanteVectorial.ConfigurarMaterial(matLinea);
        dibujanteVectorial.Dibujar(config.tipoNodo, EstadoActual ? Color.cyan : Color.gray);
        ActualizarVisual();
    }

    // Reutiliza el mismo prefab como botón en el menú emergente de selección de chips
    public void ConfigurarComoOpcion(TipoNodo tipo, Material matLinea = null)
    {
        renderizadorCuerpo.color = new Color(0.08f, 0.12f, 0.18f, 0.95f);
        renderizadorCuerpo.sortingOrder = 10;
        dibujanteVectorial.ConfigurarMaterial(matLinea);
        dibujanteVectorial.Dibujar(tipo, Color.cyan, ordenCapa: 11);
    }

    public void VincularEntradas(List<NodoRejilla> nodosEntrada)
    {
        entradas = nodosEntrada;
        foreach (var nodo in entradas)
        {
            nodo.AlCambiarEstado += Evaluar;
        }
    }

    public void Evaluar(bool _ = false)
    {
        if (Configuracion.tipoNodo == TipoNodo.FuenteEnergia || Configuracion.tipoNodo == TipoNodo.Interruptor)
        {
            AlCambiarEstado?.Invoke(EstadoActual);
            ActualizarVisual();
            return;
        }

        if (evaluando) return;
        evaluando = true;

        bool siguienteEstado = CalcularLogica();
        if (EstadoActual != siguienteEstado)
        {
            EstadoActual = siguienteEstado;
            ActualizarVisual();
            AlCambiarEstado?.Invoke(EstadoActual);
        }

        evaluando = false;
    }

    private bool CalcularLogica()
    {
        if (entradas.Count == 0) return false;

        switch (Configuracion.tipoNodo)
        {
            case TipoNodo.Cerradura:
            case TipoNodo.AND:
                foreach (var e in entradas) if (!e.EstadoActual) return false;
                return true;

            case TipoNodo.NAND:
                foreach (var e in entradas) if (!e.EstadoActual) return true;
                return false;

            case TipoNodo.OR:
                foreach (var e in entradas) if (e.EstadoActual) return true;
                return false;

            case TipoNodo.NOR:
                foreach (var e in entradas) if (e.EstadoActual) return false;
                return true;

            case TipoNodo.XOR:
                int activosXor = 0;
                foreach (var e in entradas) if (e.EstadoActual) activosXor++;
                return activosXor % 2 == 1;

            case TipoNodo.NXOR:
                int activosNxor = 0;
                foreach (var e in entradas) if (e.EstadoActual) activosNxor++;
                return activosNxor % 2 == 0;

            default:
                return false;
        }
    }

    public void Interactuar()
    {
        if (Configuracion.estaBloqueado) return;

        if (Configuracion.tipoNodo == TipoNodo.Interruptor)
        {
            EstadoActual = !EstadoActual;
            ActualizarVisual();
            AlCambiarEstado?.Invoke(EstadoActual);
            gestor.ComprobarVictoria();
        }
        else if (EsPuertaIntercambiable())
        {
            gestor.AbrirSelectorChips(this);
        }
    }

    public bool EsPuertaIntercambiable()
    {
        TipoNodo t = Configuracion.tipoNodo;
        return t == TipoNodo.AND || t == TipoNodo.OR || t == TipoNodo.XOR ||
               t == TipoNodo.NAND || t == TipoNodo.NOR || t == TipoNodo.NXOR;
    }

    public void CambiarTipoPuerta(TipoNodo nuevoTipo)
    {
        Configuracion.tipoNodo = nuevoTipo;
        dibujanteVectorial.Dibujar(nuevoTipo, EstadoActual ? Color.cyan : Color.gray);
        Evaluar();
        gestor.ComprobarVictoria();
    }

    private void ActualizarVisual()
    {
        // Base rojiza oscura si está bloqueado en ejecución; gris azulado oscuro si es operable
        renderizadorCuerpo.color = Configuracion.estaBloqueado
            ? new Color(0.28f, 0.12f, 0.12f)
            : new Color(0.12f, 0.14f, 0.18f);

        dibujanteVectorial.ActualizarColor(EstadoActual ? Color.cyan : Color.gray);
    }
}