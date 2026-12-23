using UnityEngine;

// Interruptor A, B, C o D que controla el escudo protector del receptor láser en la Sala 2.
public class InterruptorEscudo : MonoBehaviour, IInteractuable
{
    public string letra = "A";
    public bool encendido;
    public Renderer indicadorRenderer;
    public TextMesh etiqueta;
    public EscudoOptico escudo;

    MaterialPropertyBlock bloque;
    static readonly int PropBaseColor = Shader.PropertyToID("_BaseColor");
    static readonly int PropColor = Shader.PropertyToID("_Color");
    static readonly int PropEmission = Shader.PropertyToID("_EmissionColor");

    void Awake()
    {
        bloque = new MaterialPropertyBlock();
        ActualizarVisual();
    }

    public string ObtenerTextoInteraccion(InteraccionJugador jugador)
    {
        if (escudo != null && escudo.Abierto) return string.Empty;
        string estado = encendido ? "ON" : "OFF";
        return $"[Clic / E] Interruptor {letra}: {estado}";
    }

    public void Interactuar(InteraccionJugador jugador)
    {
        if (escudo != null && escudo.Abierto) return;

        encendido = !encendido;
        ActualizarVisual();

        if (jugador != null && jugador.audioEscape != null)
            jugador.audioEscape.ReproducirClick();

        if (escudo != null)
            escudo.ComprobarCombinacion();
    }

    public void ActualizarVisual()
    {
        if (bloque == null) bloque = new MaterialPropertyBlock();

        Color color = encendido ? new Color(0.15f, 0.92f, 0.85f) : new Color(0.85f, 0.22f, 0.22f);
        if (indicadorRenderer != null)
        {
            indicadorRenderer.GetPropertyBlock(bloque);
            bloque.SetColor(PropBaseColor, color);
            bloque.SetColor(PropColor, color);
            bloque.SetColor(PropEmission, color * (encendido ? 2.0f : 0.65f));
            indicadorRenderer.SetPropertyBlock(bloque);
        }

        if (etiqueta != null)
            etiqueta.text = encendido ? $"{letra}\nON" : $"{letra}\nOFF";
    }
}
