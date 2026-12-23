using UnityEngine;

// Interruptor binario individual (0 = rojo, 1 = verde emisivo) de la caja auxiliar.
public class BotonBinario : MonoBehaviour, IInteractuable
{
    public int valorBit = 4; // 4, 2 o 1
    public bool encendido;
    public Renderer indicadorRenderer;
    public CajaBinaria caja;
    public TextMesh etiquetaTexto;

    MaterialPropertyBlock bloquePropiedades;

    static readonly int PropBaseColor = Shader.PropertyToID("_BaseColor");
    static readonly int PropColor = Shader.PropertyToID("_Color");
    static readonly int PropEmission = Shader.PropertyToID("_EmissionColor");

    void Awake()
    {
        bloquePropiedades = new MaterialPropertyBlock();
        ActualizarVisual();
    }

    public string ObtenerTextoInteraccion(InteraccionJugador jugador)
    {
        if (caja != null && caja.Abierta) return string.Empty;
        string estado = encendido ? "1 (ON)" : "0 (OFF)";
        return $"[Clic / E] Bit {valorBit}: {estado}";
    }

    public void Interactuar(InteraccionJugador jugador)
    {
        if (caja != null && caja.Abierta) return;

        encendido = !encendido;
        ActualizarVisual();

        if (jugador != null && jugador.audioEscape != null)
            jugador.audioEscape.ReproducirClick();

        if (caja != null)
            caja.ComprobarCombinacion();
    }

    public void ActualizarVisual()
    {
        if (bloquePropiedades == null)
            bloquePropiedades = new MaterialPropertyBlock();

        Color colorBase = encendido ? new Color(0.18f, 0.92f, 0.35f) : new Color(0.88f, 0.2f, 0.2f);
        Color colorEmision = colorBase * (encendido ? 1.8f : 0.7f);

        if (indicadorRenderer != null)
        {
            indicadorRenderer.GetPropertyBlock(bloquePropiedades);
            bloquePropiedades.SetColor(PropBaseColor, colorBase);
            bloquePropiedades.SetColor(PropColor, colorBase);
            bloquePropiedades.SetColor(PropEmission, colorEmision);
            indicadorRenderer.SetPropertyBlock(bloquePropiedades);
        }

        if (etiquetaTexto != null)
            etiquetaTexto.text = encendido ? "1" : "0";
    }
}
