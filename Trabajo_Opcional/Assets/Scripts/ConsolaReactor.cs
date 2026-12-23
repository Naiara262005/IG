using UnityEngine;

public enum ColorReactor
{
    Morado,
    Azul,
    Verde,
    Amarillo
}

// Consola de estabilización de la Sala 3. El orden correcto es: Morado -> Azul -> Verde -> Amarillo.
public class ConsolaReactor : MonoBehaviour, IInteractuable
{
    public ColorReactor colorConsola;
    public string nombreColor = "Morada";
    public Renderer indicadorRenderer;
    public ReactorHolografico reactor;

    public bool Activada { get; private set; }

    MaterialPropertyBlock bloque;
    static readonly int PropBaseColor = Shader.PropertyToID("_BaseColor");
    static readonly int PropColor = Shader.PropertyToID("_Color");
    static readonly int PropEmission = Shader.PropertyToID("_EmissionColor");

    void Awake()
    {
        bloque = new MaterialPropertyBlock();
        EstablecerEstado(false, false);
    }

    public string ObtenerTextoInteraccion(InteraccionJugador jugador)
    {
        if (reactor != null && reactor.Estabilizado) return string.Empty;
        if (Activada) return $"Consola {nombreColor} (activada)";
        return $"[Clic / E] Activar consola {nombreColor}";
    }

    public void Interactuar(InteraccionJugador jugador)
    {
        if (reactor == null || reactor.Estabilizado || Activada) return;
        reactor.PulsarConsola(this);
    }

    public void EstablecerEstado(bool activada, bool error)
    {
        Activada = activada;
        if (indicadorRenderer == null) return;
        if (bloque == null) bloque = new MaterialPropertyBlock();

        Color baseColor = error
            ? new Color(1.0f, 0.16f, 0.16f)
            : ColorDesdeEnum(colorConsola);

        float intensidad = error ? 2.6f : (activada ? 2.8f : 0.75f);

        indicadorRenderer.GetPropertyBlock(bloque);
        bloque.SetColor(PropBaseColor, baseColor);
        bloque.SetColor(PropColor, baseColor);
        bloque.SetColor(PropEmission, baseColor * intensidad);
        indicadorRenderer.SetPropertyBlock(bloque);
    }

    public static Color ColorDesdeEnum(ColorReactor c)
    {
        switch (c)
        {
            case ColorReactor.Morado: return new Color(0.72f, 0.25f, 1.0f);
            case ColorReactor.Azul: return new Color(0.18f, 0.62f, 1.0f);
            case ColorReactor.Verde: return new Color(0.18f, 0.95f, 0.45f);
            default: return new Color(1.0f, 0.85f, 0.15f);
        }
    }
}
