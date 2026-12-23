using UnityEngine;

// Comprueba que los 3 núcleos estén en su pedestal correcto según las pistas de carga.
public class GestorEnergia : MonoBehaviour
{
    public PedestalEnergia[] pedestales = new PedestalEnergia[3];
    public VitrinaContencion vitrina;
    public TecladoSalida tecladoSalida;
    public GestorEscapeRoom gestor;
    public AudioSinteticoEscape audioEscape;

    public bool Resuelto { get; private set; }

    void Awake()
    {
        if (gestor == null) gestor = FindFirstObjectByType<GestorEscapeRoom>();
        if (audioEscape == null) audioEscape = FindFirstObjectByType<AudioSinteticoEscape>();
    }

    public void ComprobarPedestales()
    {
        if (Resuelto || pedestales == null || pedestales.Length == 0) return;

        for (int i = 0; i < pedestales.Length; i++)
        {
            if (pedestales[i] == null || !pedestales[i].EsCorrecto)
                return;
        }

        Resuelto = true;

        for (int i = 0; i < pedestales.Length; i++)
        {
            pedestales[i].Bloqueado = true;
            pedestales[i].ActualizarLed(true);
            if (pedestales[i].NucleoColocado != null)
                pedestales[i].NucleoColocado.Bloqueado = true;
        }

        if (vitrina != null) vitrina.Abrir();
        if (tecladoSalida != null) tecladoSalida.ActivarEnergia();
        if (audioEscape != null) audioEscape.ReproducirAbrir();
        if (gestor != null) gestor.NotificarEnergiaRestaurada();
    }
}
