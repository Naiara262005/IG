using UnityEngine;

// Reactor holográfico central de la Sala 3 con 3 anillos giratorios y secuencia lógica.
public class ReactorHolografico : MonoBehaviour
{
    public Renderer esferaNucleo;
    public Transform anilloExterior;   // Morado
    public Transform anilloIntermedio; // Azul
    public Transform anilloInterior;   // Verde
    public ConsolaReactor[] consolas = new ConsolaReactor[4];
    public PuertaSalida puertaFinal;
    public GestorEscapeRoom gestor;
    public AudioSinteticoEscape audioEscape;

    public bool Estabilizado { get; private set; }

    static readonly ColorReactor[] SecuenciaCorrecta =
    {
        ColorReactor.Morado,
        ColorReactor.Azul,
        ColorReactor.Verde,
        ColorReactor.Amarillo
    };

    int pasoActual;
    float temporizadorSobrecarga;
    float estabilizacionVisual;
    Material materialHolograma;

    static readonly int PropStabilized = Shader.PropertyToID("_Stabilized");
    static readonly int PropHoloColor = Shader.PropertyToID("_HoloColor");

    void Awake()
    {
        if (esferaNucleo != null)
            materialHolograma = esferaNucleo.material;
        if (gestor == null) gestor = FindFirstObjectByType<GestorEscapeRoom>();
        if (audioEscape == null) audioEscape = FindFirstObjectByType<AudioSinteticoEscape>();
    }

    void Update()
    {
        float objetivo = Estabilizado ? 1f : (pasoActual / (float)SecuenciaCorrecta.Length);
        estabilizacionVisual = Mathf.Lerp(estabilizacionVisual, objetivo, Time.deltaTime * 2.5f);

        if (materialHolograma != null)
        {
            materialHolograma.SetFloat(PropStabilized, estabilizacionVisual);
            if (temporizadorSobrecarga > 0f)
                materialHolograma.SetColor(PropHoloColor, new Color(2.8f, 0.25f, 0.2f, 0.92f));
            else
                materialHolograma.SetColor(PropHoloColor, new Color(0.20f, 0.88f, 2.4f, 0.72f));
        }

        float factorVel = Mathf.Lerp(1.0f, 0.35f, estabilizacionVisual);
        if (anilloExterior != null)
            anilloExterior.Rotate(new Vector3(12f, 24f, 6f) * (Time.deltaTime * factorVel), Space.Self);
        if (anilloIntermedio != null)
            anilloIntermedio.Rotate(new Vector3(-18f, 16f, 28f) * (Time.deltaTime * factorVel), Space.Self);
        if (anilloInterior != null)
            anilloInterior.Rotate(new Vector3(32f, -26f, 14f) * (Time.deltaTime * factorVel), Space.Self);

        if (temporizadorSobrecarga > 0f)
        {
            temporizadorSobrecarga -= Time.deltaTime;
            if (temporizadorSobrecarga <= 0f)
                ReiniciarConsolas();
        }
    }

    public void PulsarConsola(ConsolaReactor consola)
    {
        if (Estabilizado || temporizadorSobrecarga > 0f || consola == null) return;

        if (consola.colorConsola == SecuenciaCorrecta[pasoActual])
        {
            consola.EstablecerEstado(true, false);
            pasoActual++;
            if (audioEscape != null) audioEscape.ReproducirEncajar();

            if (pasoActual >= SecuenciaCorrecta.Length)
            {
                Estabilizado = true;
                if (audioEscape != null) audioEscape.ReproducirVictoria();
                if (puertaFinal != null) puertaFinal.Abrir();
                if (gestor != null) gestor.NotificarReactorEstabilizado();
            }
            return;
        }

        // Orden incorrecto: sobrecarga roja breve y reinicio de secuencia.
        temporizadorSobrecarga = 0.85f;
        pasoActual = 0;
        if (consolas != null)
        {
            for (int i = 0; i < consolas.Length; i++)
            {
                if (consolas[i] != null)
                    consolas[i].EstablecerEstado(false, true);
            }
        }

        if (audioEscape != null) audioEscape.ReproducirError();
        if (gestor != null) gestor.NotificarErrorReactor();
    }

    void ReiniciarConsolas()
    {
        if (consolas == null) return;
        for (int i = 0; i < consolas.Length; i++)
        {
            if (consolas[i] != null)
                consolas[i].EstablecerEstado(false, false);
        }
    }
}
