using UnityEngine;

// Disuelve la barrera láser (shader), activa partículas y desliza las hojas de la puerta al acertar el código.
public class PuertaSalida : MonoBehaviour
{
    public Renderer barreraLaser;
    public Collider colliderBloqueo;
    public ParticleSystem particulasEscape;
    public Transform hojaIzquierda;
    public Transform hojaDerecha;
    public float desplazamientoHojas = 1.05f;
    public float duracionDisolucion = 1.25f;
    public float velocidadPuerta = 2.1f;
    public bool esSalidaFinal = true;
    public int salaDestino = 2;
    public string nombreSiguienteEscena = "";
    public float retrasoVictoriaAutomatica = 3.2f;
    public GestorEscapeRoom gestor;
    public AudioSinteticoEscape audioEscape;

    bool abierta;
    bool jugadorCruzo;
    float tiempoDesdeApertura;
    Vector3 izqCerrada;
    Vector3 izqAbierta;
    Vector3 derCerrada;
    Vector3 derAbierta;
    Material materialBarrera;

    static readonly int PropDissolve = Shader.PropertyToID("_Dissolve");

    void Awake()
    {
        if (hojaIzquierda != null)
        {
            izqCerrada = hojaIzquierda.localPosition;
            izqAbierta = izqCerrada + Vector3.left * desplazamientoHojas;
        }
        if (hojaDerecha != null)
        {
            derCerrada = hojaDerecha.localPosition;
            derAbierta = derCerrada + Vector3.right * desplazamientoHojas;
        }

        if (barreraLaser != null)
        {
            materialBarrera = barreraLaser.material;
            materialBarrera.SetFloat(PropDissolve, 0f);
        }

        if (gestor == null) gestor = FindFirstObjectByType<GestorEscapeRoom>();
        if (audioEscape == null) audioEscape = FindFirstObjectByType<AudioSinteticoEscape>();
    }

    void Update()
    {
        if (!abierta) return;

        tiempoDesdeApertura += Time.deltaTime;

        if (materialBarrera != null)
        {
            float d = Mathf.Clamp01(tiempoDesdeApertura / Mathf.Max(0.1f, duracionDisolucion));
            materialBarrera.SetFloat(PropDissolve, d);
            if (d >= 1f && barreraLaser != null && barreraLaser.enabled)
                barreraLaser.enabled = false;
        }

        if (hojaIzquierda != null)
            hojaIzquierda.localPosition = Vector3.Lerp(hojaIzquierda.localPosition, izqAbierta, Time.deltaTime * velocidadPuerta);
        if (hojaDerecha != null)
            hojaDerecha.localPosition = Vector3.Lerp(hojaDerecha.localPosition, derAbierta, Time.deltaTime * velocidadPuerta);

        if (esSalidaFinal && retrasoVictoriaAutomatica > 0f && tiempoDesdeApertura >= retrasoVictoriaAutomatica && gestor != null)
            gestor.CompletarEscape();
    }

    public void Abrir()
    {
        if (abierta) return;
        abierta = true;
        tiempoDesdeApertura = 0f;

        if (colliderBloqueo != null)
            colliderBloqueo.enabled = false;

        if (particulasEscape != null)
            particulasEscape.Play();

        if (audioEscape != null)
            audioEscape.ReproducirAbrir();
    }

    void OnTriggerEnter(Collider other)
    {
        if (!abierta || jugadorCruzo || gestor == null) return;
        if (other.GetComponent<JugadorPrimeraPersona>() == null) return;

        jugadorCruzo = true;
        if (esSalidaFinal)
            gestor.CompletarEscape();
        else if (!string.IsNullOrEmpty(nombreSiguienteEscena))
            gestor.AvanzarASiguienteEscena(nombreSiguienteEscena);
        else
            gestor.NotificarEntradaSala(salaDestino);
    }
}
