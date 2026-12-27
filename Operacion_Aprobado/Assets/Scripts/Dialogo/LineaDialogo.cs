using System;
using UnityEngine;

// Normal = se dice en voz alta, Pensamiento = nube gris, Tutorial = panel con pestana TUTORIAL
public enum TipoDialogo
{
    Normal,
    Pensamiento,
    Tutorial
}

[Serializable]
public struct LineaDialogo
{
    public TipoDialogo tipo;
    public string hablante;

    [TextArea(2, 5)]
    public string texto;

    public LineaDialogo(TipoDialogo tipo, string texto, string hablante = null)
    {
        this.tipo = tipo;
        this.texto = texto;
        this.hablante = hablante;
    }

    // Atajos para no tener que escribir el tipo a mano
    public static LineaDialogo Normal(string texto, string hablante = null)
    {
        return new LineaDialogo(TipoDialogo.Normal, texto, hablante);
    }

    public static LineaDialogo Pensamiento(string texto)
    {
        return new LineaDialogo(TipoDialogo.Pensamiento, texto);
    }

    public static LineaDialogo Tutorial(string texto)
    {
        return new LineaDialogo(TipoDialogo.Tutorial, texto);
    }
}
