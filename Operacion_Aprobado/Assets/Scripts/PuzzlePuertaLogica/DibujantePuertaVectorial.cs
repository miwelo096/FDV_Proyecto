using System.Collections.Generic;
using UnityEngine;

public class DibujantePuertaVectorial : MonoBehaviour
{
    [SerializeField] private float grosorLinea = 0.06f;
    [SerializeField] private Material materialLinea;

    private List<LineRenderer> trazos = new List<LineRenderer>();
    private int ordenCapaActual = 2;

    public void ConfigurarMaterial(Material mat)
    {
        if (mat != null) materialLinea = mat;
    }

    public void Dibujar(TipoNodo tipo, Color colorInicial, int ordenCapa = 2)
    {
        ordenCapaActual = ordenCapa;
        LimpiarTrazos();

        switch (tipo)
        {
            case TipoNodo.AND:
                CrearTrazo(new Vector3[] { new(-0.45f, 0.2f), new(-0.25f, 0.2f) });
                CrearTrazo(new Vector3[] { new(-0.45f, -0.2f), new(-0.25f, -0.2f) });
                CrearTrazo(GenerarArco(-0.25f, 0f, 0.35f, -90f, 90f, 16, true));
                CrearTrazo(new Vector3[] { new(0.1f, 0f), new(0.45f, 0f) });
                break;

            case TipoNodo.NAND:
                CrearTrazo(new Vector3[] { new(-0.45f, 0.2f), new(-0.28f, 0.2f) });
                CrearTrazo(new Vector3[] { new(-0.45f, -0.2f), new(-0.28f, -0.2f) });
                CrearTrazo(GenerarArco(-0.28f, 0f, 0.31f, -90f, 90f, 16, true));
                CrearTrazo(GenerarArco(0.10f, 0f, 0.07f, 0f, 360f, 16, false));
                CrearTrazo(new Vector3[] { new(0.17f, 0f), new(0.45f, 0f) });
                break;

            case TipoNodo.OR:
                CrearTrazo(new Vector3[] { new(-0.45f, 0.2f), new(-0.2f, 0.2f) });
                CrearTrazo(new Vector3[] { new(-0.45f, -0.2f), new(-0.2f, -0.2f) });
                CrearTrazo(GenerarOrCuerpo(0f));
                CrearTrazo(new Vector3[] { new(0.25f, 0f), new(0.45f, 0f) });
                break;

            case TipoNodo.NOR:
                CrearTrazo(new Vector3[] { new(-0.45f, 0.2f), new(-0.24f, 0.2f) });
                CrearTrazo(new Vector3[] { new(-0.45f, -0.2f), new(-0.24f, -0.2f) });
                CrearTrazo(GenerarOrCuerpo(-0.08f));
                CrearTrazo(GenerarArco(0.24f, 0f, 0.07f, 0f, 360f, 16, false));
                CrearTrazo(new Vector3[] { new(0.31f, 0f), new(0.45f, 0f) });
                break;

            case TipoNodo.XOR:
                CrearTrazo(new Vector3[] { new(-0.45f, 0.2f), new(-0.25f, 0.2f) });
                CrearTrazo(new Vector3[] { new(-0.45f, -0.2f), new(-0.25f, -0.2f) });
                CrearTrazo(GenerarArco(-0.35f, 0f, 0.35f, -55f, 55f, 12, false));
                CrearTrazo(GenerarOrCuerpo(0.05f));
                CrearTrazo(new Vector3[] { new(0.3f, 0f), new(0.45f, 0f) });
                break;

            case TipoNodo.NXOR:
                CrearTrazo(new Vector3[] { new(-0.45f, 0.2f), new(-0.28f, 0.2f) });
                CrearTrazo(new Vector3[] { new(-0.45f, -0.2f), new(-0.28f, -0.2f) });
                CrearTrazo(GenerarArco(-0.38f, 0f, 0.33f, -55f, 55f, 12, false));
                CrearTrazo(GenerarOrCuerpo(-0.04f));
                CrearTrazo(GenerarArco(0.28f, 0f, 0.07f, 0f, 360f, 16, false));
                CrearTrazo(new Vector3[] { new(0.35f, 0f), new(0.45f, 0f) });
                break;

            case TipoNodo.FuenteEnergia:
                CrearTrazo(new Vector3[] { new(-0.3f, 0.3f), new(0.25f, 0.3f), new(0.25f, -0.3f), new(-0.3f, -0.3f), new(-0.3f, 0.3f) });
                CrearTrazo(new Vector3[] { new(0.02f, 0.18f), new(-0.08f, 0f), new(0.05f, 0f), new(-0.05f, -0.18f) });
                CrearTrazo(new Vector3[] { new(0.25f, 0f), new(0.45f, 0f) });
                break;

            case TipoNodo.Interruptor:
                CrearTrazo(GenerarArco(-0.05f, 0f, 0.3f, 0f, 360f, 24, false));
                CrearTrazo(new Vector3[] { new(-0.2f, -0.1f), new(0.1f, 0.12f) });
                CrearTrazo(new Vector3[] { new(0.25f, 0f), new(0.45f, 0f) });
                break;

            case TipoNodo.Cerradura:
                CrearTrazo(new Vector3[] { new(-0.45f, 0f), new(-0.2f, 0f) });
                CrearTrazo(new Vector3[] { new(-0.2f, 0.05f), new(0.25f, 0.05f), new(0.25f, -0.3f), new(-0.2f, -0.3f), new(-0.2f, 0.05f) });
                CrearTrazo(GenerarArco(0.025f, 0.05f, 0.14f, 0f, 180f, 12, false));
                break;
        }

        ActualizarColor(colorInicial);
    }

    public void ActualizarColor(Color color)
    {
        foreach (var lr in trazos)
        {
            if (lr != null) lr.startColor = lr.endColor = color;
        }
    }

    private void CrearTrazo(Vector3[] puntos)
    {
        GameObject obj = new GameObject("Trazo");
        obj.transform.SetParent(transform, false);
        LineRenderer lr = obj.AddComponent<LineRenderer>();

        lr.useWorldSpace = false;
        lr.startWidth = lr.endWidth = grosorLinea;
        lr.numCornerVertices = lr.numCapVertices = 4;
        lr.sortingOrder = ordenCapaActual;
        lr.material = materialLinea != null ? materialLinea : new Material(Shader.Find("Sprites/Default"));

        lr.positionCount = puntos.Length;
        lr.SetPositions(puntos);
        trazos.Add(lr);
    }

    private Vector3[] GenerarArco(float cx, float cy, float radio, float angInicio, float angFin, int segmentos, bool cerrarIzq)
    {
        List<Vector3> pts = new List<Vector3>();
        if (cerrarIzq) pts.Add(new Vector3(cx, cy + radio, 0));

        for (int i = 0; i <= segmentos; i++)
        {
            float rad = Mathf.Lerp(angFin, angInicio, (float)i / segmentos) * Mathf.Deg2Rad;
            pts.Add(new Vector3(cx + Mathf.Cos(rad) * radio, cy + Mathf.Sin(rad) * radio, 0));
        }

        if (cerrarIzq)
        {
            pts.Add(new Vector3(cx, cy - radio, 0));
            pts.Add(new Vector3(cx, cy + radio, 0));
        }
        return pts.ToArray();
    }

    private Vector3[] GenerarOrCuerpo(float offsetX)
    {
        return new Vector3[]
        {
            new(-0.25f + offsetX, 0.32f),
            new(0.02f + offsetX, 0.28f),
            new(0.25f + offsetX, 0f),
            new(0.02f + offsetX, -0.28f),
            new(-0.25f + offsetX, -0.32f),
            new(-0.15f + offsetX, 0f),
            new(-0.25f + offsetX, 0.32f)
        };
    }

    private void LimpiarTrazos()
    {
        foreach (var lr in trazos)
        {
            if (lr != null) Destroy(lr.gameObject);
        }
        trazos.Clear();
    }
}