using TMPro;
using UnityEngine;

public class InterfazDialogo : MonoBehaviour
{
    [SerializeField] private Canvas canvas;
    [SerializeField] private GameObject panelNormal;
    [SerializeField] private GameObject panelPensamiento;
    [SerializeField] private GameObject panelTutorial;
    [SerializeField] private RectTransform pestanaNombre;
    [SerializeField] private TMP_Text nombreNormal;
    [SerializeField] private TMP_Text mensajeNormal;
    [SerializeField] private TMP_Text mensajePensamiento;
    [SerializeField] private TMP_Text mensajeTutorial;

    private void Awake()
    {
        if (canvas == null) canvas = GetComponent<Canvas>();

        if (!ReferenciasValidas())
        {
            Debug.LogError("InterfazDialogo: faltan referencias en el prefab.", this);
            enabled = false;
            return;
        }

        Ocultar();
    }

    public void Mostrar(LineaDialogo linea)
    {
        if (!gameObject.activeSelf) gameObject.SetActive(true);
        if (!ReferenciasValidas()) return;

        canvas.enabled = true;

        panelNormal.SetActive(linea.tipo == TipoDialogo.Normal);
        panelPensamiento.SetActive(linea.tipo == TipoDialogo.Pensamiento);
        panelTutorial.SetActive(linea.tipo == TipoDialogo.Tutorial);

        string texto = linea.texto ?? string.Empty;

        switch (linea.tipo)
        {
            case TipoDialogo.Normal:
                mensajeNormal.text = texto;

                string hablante = linea.hablante == null ? string.Empty : linea.hablante.Trim();
                bool mostrarNombre = hablante.Length > 0;
                pestanaNombre.gameObject.SetActive(mostrarNombre);

                if (mostrarNombre)
                {
                    nombreNormal.text = hablante;
                    // la pestana se adapta al largo del nombre
                    float ancho = Mathf.Max(190f, nombreNormal.GetPreferredValues(hablante).x + 64f);
                    pestanaNombre.sizeDelta = new Vector2(ancho, 54f);
                }
                break;

            case TipoDialogo.Pensamiento:
                mensajePensamiento.text = texto;
                break;

            case TipoDialogo.Tutorial:
                mensajeTutorial.text = texto;
                break;
        }
    }

    public void Ocultar()
    {
        if (canvas != null) canvas.enabled = false;
        if (panelNormal != null) panelNormal.SetActive(false);
        if (panelPensamiento != null) panelPensamiento.SetActive(false);
        if (panelTutorial != null) panelTutorial.SetActive(false);
    }

    private bool ReferenciasValidas()
    {
        return canvas != null &&
            panelNormal != null &&
            panelPensamiento != null &&
            panelTutorial != null &&
            pestanaNombre != null &&
            nombreNormal != null &&
            mensajeNormal != null &&
            mensajePensamiento != null &&
            mensajeTutorial != null;
    }
}
