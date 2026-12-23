using UnityEngine;

// Pedestal de energía que acepta un núcleo y notifica al GestorEnergia.
public class PedestalEnergia : MonoBehaviour, IInteractuable
{
    public string simbolo = "△";
    public ColorNucleo colorEsperado = ColorNucleo.Cian;
    public Transform puntoEncaje;
    public Renderer aroLed;
    public GestorEnergia gestorEnergia;

    public NucleoEnergia NucleoColocado { get; private set; }
    public bool Bloqueado { get; set; }
    public bool EsCorrecto => NucleoColocado != null && NucleoColocado.colorNucleo == colorEsperado;

    MaterialPropertyBlock bloquePropiedades;
    static readonly int PropBaseColor = Shader.PropertyToID("_BaseColor");
    static readonly int PropColor = Shader.PropertyToID("_Color");
    static readonly int PropEmission = Shader.PropertyToID("_EmissionColor");

    void Awake()
    {
        bloquePropiedades = new MaterialPropertyBlock();
        ActualizarLed(false);
    }

    public string ObtenerTextoInteraccion(InteraccionJugador jugador)
    {
        if (Bloqueado || jugador == null) return string.Empty;

        if (NucleoColocado == null && jugador.NucleoEnMano != null)
            return $"[Clic / E] Colocar {jugador.NucleoEnMano.nombreVisible} en pedestal {simbolo}";

        if (NucleoColocado != null && jugador.NucleoEnMano == null)
            return $"[Clic / E] Retirar {NucleoColocado.nombreVisible} del pedestal {simbolo}";

        if (NucleoColocado != null && jugador.NucleoEnMano != null)
            return $"[Clic / E] Intercambiar {jugador.NucleoEnMano.nombreVisible} por {NucleoColocado.nombreVisible} en pedestal {simbolo}";

        return string.Empty;
    }

    public void Interactuar(InteraccionJugador jugador)
    {
        if (Bloqueado || jugador == null) return;

        if (NucleoColocado == null && jugador.NucleoEnMano != null)
        {
            NucleoEnergia nucleo = jugador.SoltarNucleo();
            NucleoColocado = nucleo;
            nucleo.ColocarEnPedestal(puntoEncaje != null ? puntoEncaje : transform, this);

            if (jugador.audioEscape != null)
                jugador.audioEscape.ReproducirEncajar();

            ActualizarLed(false);
            if (gestorEnergia != null)
                gestorEnergia.ComprobarPedestales();
            return;
        }

        if (NucleoColocado != null && jugador.NucleoEnMano != null)
        {
            NucleoEnergia nucleoAnterior = NucleoColocado;
            NucleoEnergia nucleoNuevo = jugador.SoltarNucleo();

            nucleoAnterior.PedestalActual = null;
            NucleoColocado = nucleoNuevo;
            nucleoNuevo.ColocarEnPedestal(puntoEncaje != null ? puntoEncaje : transform, this);
            jugador.CogerNucleo(nucleoAnterior);

            if (jugador.audioEscape != null)
                jugador.audioEscape.ReproducirEncajar();

            ActualizarLed(false);
            if (gestorEnergia != null)
                gestorEnergia.ComprobarPedestales();
            return;
        }

        if (NucleoColocado != null && jugador.NucleoEnMano == null)
        {
            NucleoEnergia nucleo = NucleoColocado;
            LiberarNucleo();
            jugador.CogerNucleo(nucleo);
            if (gestorEnergia != null)
                gestorEnergia.ComprobarPedestales();
        }
    }

    public void LiberarNucleo()
    {
        if (NucleoColocado != null)
            NucleoColocado.PedestalActual = null;
        NucleoColocado = null;
        ActualizarLed(false);
    }

    public void ActualizarLed(bool resuelto)
    {
        if (aroLed == null) return;
        if (bloquePropiedades == null)
            bloquePropiedades = new MaterialPropertyBlock();

        Color color;
        if (resuelto)
            color = new Color(0.15f, 1.0f, 0.42f);
        else if (NucleoColocado != null)
            color = ColorDesdeNucleo(NucleoColocado.colorNucleo);
        else
            color = new Color(0.28f, 0.36f, 0.48f);

        aroLed.GetPropertyBlock(bloquePropiedades);
        bloquePropiedades.SetColor(PropBaseColor, color);
        bloquePropiedades.SetColor(PropColor, color);
        bloquePropiedades.SetColor(PropEmission, color * (resuelto ? 2.1f : (NucleoColocado != null ? 1.5f : 0.35f)));
        aroLed.SetPropertyBlock(bloquePropiedades);
    }

    static Color ColorDesdeNucleo(ColorNucleo tipo)
    {
        switch (tipo)
        {
            case ColorNucleo.Cian: return new Color(0.1f, 0.9f, 1.0f);
            case ColorNucleo.Magenta: return new Color(1.0f, 0.2f, 0.85f);
            default: return new Color(1.0f, 0.88f, 0.15f);
        }
    }
}
