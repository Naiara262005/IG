using UnityEngine;

// Receptor del circuito láser de la Sala 2. Al recibir el haz seguido durante 1 s abre la puerta a la Sala 3.
public class ReceptorLaser : MonoBehaviour
{
    public float duracionCarga = 1.0f;
    public Renderer nucleoRenderer;
    public PuertaSalida puertaSalida;
    public GestorEscapeRoom gestor;
    public AudioSinteticoEscape audioEscape;

    public bool Activado { get; private set; }

    float cargaActual;
    bool recibioEsteFrame;
    MaterialPropertyBlock bloque;
    static readonly int PropBaseColor = Shader.PropertyToID("_BaseColor");
    static readonly int PropColor = Shader.PropertyToID("_Color");
    static readonly int PropEmission = Shader.PropertyToID("_EmissionColor");

    void Awake()
    {
        bloque = new MaterialPropertyBlock();
        if (gestor == null) gestor = FindFirstObjectByType<GestorEscapeRoom>();
        if (audioEscape == null) audioEscape = FindFirstObjectByType<AudioSinteticoEscape>();
        ActualizarVisual();
    }

    void LateUpdate()
    {
        if (Activado)
        {
            recibioEsteFrame = false;
            return;
        }

        if (!recibioEsteFrame && cargaActual > 0f)
        {
            cargaActual = Mathf.Max(0f, cargaActual - Time.deltaTime * 1.4f);
            ActualizarVisual();
        }
        recibioEsteFrame = false;
    }

    public void RegistrarImpacto(float deltaTime)
    {
        if (Activado) return;
        recibioEsteFrame = true;
        cargaActual = Mathf.Min(duracionCarga, cargaActual + deltaTime);
        ActualizarVisual();

        if (cargaActual >= duracionCarga)
        {
            Activado = true;
            ActualizarVisual();
            if (audioEscape != null) audioEscape.ReproducirVictoria();
            if (puertaSalida != null) puertaSalida.Abrir();
            if (gestor != null) gestor.NotificarOpticaResuelta();
        }
    }

    void ActualizarVisual()
    {
        if (nucleoRenderer == null) return;
        if (bloque == null) bloque = new MaterialPropertyBlock();

        float t = duracionCarga > 0f ? cargaActual / duracionCarga : 0f;
        Color color = Activado
            ? new Color(0.18f, 1.0f, 0.45f)
            : Color.Lerp(new Color(0.95f, 0.22f, 0.22f), new Color(1.0f, 0.85f, 0.15f), t);

        nucleoRenderer.GetPropertyBlock(bloque);
        bloque.SetColor(PropBaseColor, color);
        bloque.SetColor(PropColor, color);
        bloque.SetColor(PropEmission, color * (Activado ? 2.6f : (0.9f + t * 1.4f)));
        nucleoRenderer.SetPropertyBlock(bloque);
    }
}
