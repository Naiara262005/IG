using UnityEngine;

// Consola numérica 3D junto a la puerta. Bloqueada hasta completar la estación de energía.
public class TecladoSalida : MonoBehaviour
{
    public string codigoCorrecto = "3725";
    public TextMesh pantallaTexto;
    public Renderer estadoLed;
    public PuertaSalida puertaSalida;
    public GestorEscapeRoom gestor;
    public AudioSinteticoEscape audioEscape;

    public bool ConEnergia { get; private set; }
    public bool Desbloqueado { get; private set; }

    string entradaActual = string.Empty;
    float temporizadorError;
    MaterialPropertyBlock bloquePropiedades;

    static readonly int PropBaseColor = Shader.PropertyToID("_BaseColor");
    static readonly int PropColor = Shader.PropertyToID("_Color");
    static readonly int PropEmission = Shader.PropertyToID("_EmissionColor");

    void Awake()
    {
        bloquePropiedades = new MaterialPropertyBlock();
        if (gestor == null) gestor = FindFirstObjectByType<GestorEscapeRoom>();
        if (audioEscape == null) audioEscape = FindFirstObjectByType<AudioSinteticoEscape>();
        ActualizarPantalla();
        ActualizarLed(new Color(0.55f, 0.14f, 0.14f), 0.6f);
    }

    void Update()
    {
        if (temporizadorError <= 0f) return;

        temporizadorError -= Time.deltaTime;
        if (temporizadorError <= 0f && !Desbloqueado && ConEnergia)
        {
            entradaActual = string.Empty;
            ActualizarPantalla();
            ActualizarLed(new Color(0.15f, 0.78f, 1f), 1.0f);
        }
    }

    public void ActivarEnergia()
    {
        ConEnergia = true;
        entradaActual = string.Empty;
        ActualizarPantalla();
        ActualizarLed(new Color(0.15f, 0.78f, 1f), 1.0f);
    }

    public void PulsarTecla(string valor)
    {
        if (!ConEnergia || Desbloqueado || temporizadorError > 0f) return;

        if (valor == "C")
        {
            entradaActual = string.Empty;
            if (audioEscape != null) audioEscape.ReproducirTecla();
            ActualizarPantalla();
            return;
        }

        if (valor == "OK")
        {
            ComprobarCodigo();
            return;
        }

        if (entradaActual.Length < codigoCorrecto.Length)
        {
            entradaActual += valor;
            if (audioEscape != null) audioEscape.ReproducirTecla();
            ActualizarPantalla();
        }
    }

    void ComprobarCodigo()
    {
        if (entradaActual == codigoCorrecto)
        {
            Desbloqueado = true;
            if (pantallaTexto != null)
            {
                pantallaTexto.text = "ACCESO OK";
                pantallaTexto.color = new Color(0.25f, 1f, 0.45f);
            }
            ActualizarLed(new Color(0.2f, 1f, 0.4f), 2.2f);
            if (audioEscape != null) audioEscape.ReproducirVictoria();
            if (puertaSalida != null) puertaSalida.Abrir();
            if (gestor != null) gestor.NotificarPuertaDesbloqueada();
            return;
        }

        temporizadorError = 1.0f;
        if (pantallaTexto != null)
        {
            pantallaTexto.text = "ERROR";
            pantallaTexto.color = new Color(1f, 0.25f, 0.25f);
        }
        ActualizarLed(new Color(1f, 0.15f, 0.15f), 2.4f);
        if (audioEscape != null) audioEscape.ReproducirError();
    }

    void ActualizarPantalla()
    {
        if (pantallaTexto == null) return;

        if (!ConEnergia)
        {
            pantallaTexto.text = "SIN ENERGIA";
            pantallaTexto.color = new Color(1f, 0.35f, 0.3f);
            return;
        }

        string texto = entradaActual.PadRight(codigoCorrecto.Length, '-');
        pantallaTexto.text = texto;
        pantallaTexto.color = new Color(0.2f, 0.95f, 1f);
    }

    void ActualizarLed(Color color, float intensidad)
    {
        if (estadoLed == null) return;
        if (bloquePropiedades == null)
            bloquePropiedades = new MaterialPropertyBlock();

        estadoLed.GetPropertyBlock(bloquePropiedades);
        bloquePropiedades.SetColor(PropBaseColor, color);
        bloquePropiedades.SetColor(PropColor, color);
        bloquePropiedades.SetColor(PropEmission, color * intensidad);
        estadoLed.SetPropertyBlock(bloquePropiedades);
    }
}
