using UnityEngine;

// Entrada binaria interactuable (0/1) del circuito lógico de la Sala 2.
public class BotonLogico : MonoBehaviour, IInteractuable
{
    public string nombreEntrada = "X3";
    public bool valor = true;
    public Renderer indicadorRenderer;
    public TextMesh textoValor;
    public CircuitoLogicoOptica circuito;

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
        if (circuito != null && circuito.Resuelto) return string.Empty;
        string estado = valor ? "1" : "0";
        return $"[Clic / E] Entrada {nombreEntrada}: {estado}";
    }

    public void Interactuar(InteraccionJugador jugador)
    {
        if (circuito != null && circuito.Resuelto) return;

        valor = !valor;
        ActualizarVisual();

        if (jugador != null && jugador.audioEscape != null)
            jugador.audioEscape.ReproducirClick();

        if (circuito != null)
            circuito.EvaluarCircuito();
    }

    public void ActualizarVisual()
    {
        if (bloquePropiedades == null)
            bloquePropiedades = new MaterialPropertyBlock();

        Color colorBase = valor ? new Color(0.16f, 0.90f, 0.38f) : new Color(0.86f, 0.20f, 0.22f);
        Color colorEmision = colorBase * (valor ? 1.8f : 0.75f);

        if (indicadorRenderer != null)
        {
            indicadorRenderer.GetPropertyBlock(bloquePropiedades);
            bloquePropiedades.SetColor(PropBaseColor, colorBase);
            bloquePropiedades.SetColor(PropColor, colorBase);
            bloquePropiedades.SetColor(PropEmission, colorEmision);
            indicadorRenderer.SetPropertyBlock(bloquePropiedades);
        }

        if (textoValor != null)
            textoValor.text = valor ? "1" : "0";
    }
}
