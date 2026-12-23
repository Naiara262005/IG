using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Interfaz Screen Space - Overlay: retícula, estado, cronómetro, pistas y pantalla de victoria.
public class HudEscapeRoom : MonoBehaviour
{
    public GestorEscapeRoom gestor;
    public InteraccionJugador interaccion;

    [Header("Elementos HUD")]
    public Image reticula;
    public Text textoInteraccion;
    public Text textoEstado;
    public Text textoCronometro;
    public Text textoMensaje;
    public GameObject panelMensaje;

    [Header("Panel de Victoria")]
    public GameObject panelVictoria;
    public Text textoTiempoFinal;
    public Button botonReiniciar;

    [Header("Visor de Pistas")]
    public GameObject panelVisorPista;
    public Text textoTituloVisor;
    public RawImage imagenVisor;

    const float MaxAnchoVisor = 1360f;
    const float MaxAltoVisor = 760f;

    float temporizadorMensaje;

    void Awake()
    {
        if (gestor == null) gestor = FindFirstObjectByType<GestorEscapeRoom>();
        if (interaccion == null) interaccion = FindFirstObjectByType<InteraccionJugador>();

        if (panelVictoria != null)
            panelVictoria.SetActive(false);
        if (panelMensaje != null)
            panelMensaje.SetActive(false);
        if (panelVisorPista != null)
            panelVisorPista.SetActive(false);
        if (botonReiniciar != null)
            botonReiniciar.onClick.AddListener(ReiniciarEscena);

        if (Application.isMobilePlatform)
        {
            if (GetComponent<ControlesTactilesMovil>() == null)
                gameObject.AddComponent<ControlesTactilesMovil>();

            Transform ctrl = transform.Find("Controles");
            if (ctrl != null)
                ctrl.gameObject.SetActive(false);

            if (panelVisorPista != null)
            {
                Text[] textosVisor = panelVisorPista.GetComponentsInChildren<Text>(true);
                for (int i = 0; i < textosVisor.Length; i++)
                {
                    if (textosVisor[i] != null && textosVisor[i].name == "PieVisor")
                        textosVisor[i].text = "Toca la pantalla para cerrar";
                }
            }
        }
    }

    void Update()
    {
        if (gestor != null && textoCronometro != null)
            textoCronometro.text = $"Sala {gestor.SalaActual}/3 · {FormatearTiempo(gestor.TiempoTranscurrido)}";

        if (temporizadorMensaje > 0f)
        {
            temporizadorMensaje -= Time.deltaTime;
            if (temporizadorMensaje <= 0f && panelMensaje != null)
                panelMensaje.SetActive(false);
        }

        ActualizarReticula();
        ActualizarEstadoMano();
    }

    void ActualizarReticula()
    {
        bool hayObjetivo = interaccion != null && interaccion.ObjetivoActual != null;
        if (reticula != null)
        {
            reticula.color = hayObjetivo ? new Color(0.25f, 0.95f, 1f, 0.95f) : new Color(1f, 1f, 1f, 0.72f);
            reticula.rectTransform.localScale = hayObjetivo ? Vector3.one * 1.45f : Vector3.one;
        }

        if (textoInteraccion != null)
            textoInteraccion.text = hayObjetivo ? AdaptarTextoPlataforma(interaccion.TextoObjetivoActual) : string.Empty;
    }

    void ActualizarEstadoMano()
    {
        if (textoEstado == null || interaccion == null) return;

        bool movil = Application.isMobilePlatform;
        string nucleo = interaccion.NucleoEnMano != null
            ? (movil ? interaccion.NucleoEnMano.nombreVisible : $"{interaccion.NucleoEnMano.nombreVisible} [Q soltar]")
            : "Ninguno";
        string escaner = interaccion.EscanerEquipado == null
            ? "No adquirido"
            : (interaccion.EscanerEquipado.Encendido
                ? (movil ? "Encendido" : "Encendido [F]")
                : (movil ? "Apagado" : "Apagado [F]"));

        textoEstado.text = $"Núcleo en mano: {nucleo}  |  Escáner UV: {escaner}";
    }

    public void MostrarMensaje(string texto, float duracion = 5f)
    {
        if (textoMensaje != null)
            textoMensaje.text = AdaptarTextoPlataforma(texto);
        if (panelMensaje != null)
            panelMensaje.SetActive(true);
        temporizadorMensaje = duracion;
    }

    static string AdaptarTextoPlataforma(string texto)
    {
        if (!Application.isMobilePlatform || string.IsNullOrEmpty(texto))
            return texto;

        return texto
            .Replace("[Clic / E] ", "Toca · ")
            .Replace("[Clic / E]", "Toca")
            .Replace("Pulsa [F] o clic derecho", "Pulsa el botón [UV]")
            .Replace("([F] Escáner UV)", "(botón UV)")
            .Replace("Pulsa [H]", "Pulsa [PISTA]")
            .Replace("[H]", "[PISTA]")
            .Replace("[F]", "[UV]")
            .Replace("[Q]", "[SOLTAR]");
    }

    public void MostrarVictoria(float tiempoSegundos, float tSala1 = 0f, float tSala2 = 0f, float tSala3 = 0f)
    {
        OcultarVisorPista();
        if (panelMensaje != null)
            panelMensaje.SetActive(false);
        if (textoInteraccion != null)
            textoInteraccion.text = string.Empty;
        if (textoTiempoFinal != null)
            textoTiempoFinal.text =
                $"Tiempo total: {FormatearTiempo(tiempoSegundos)}\n" +
                $"Sala 1: {FormatearTiempo(tSala1)}  ·  Sala 2: {FormatearTiempo(tSala2)}  ·  Sala 3: {FormatearTiempo(tSala3)}";
        if (panelVictoria != null)
            panelVictoria.SetActive(true);
    }

    public void MostrarVisorPista(string titulo, Texture2D textura, Color tinte)
    {
        if (textoTituloVisor != null)
            textoTituloVisor.text = titulo;

        if (imagenVisor != null && textura != null)
        {
            imagenVisor.texture = textura;
            imagenVisor.color = tinte;

            float proporcion = textura.height > 0 ? textura.width / (float)textura.height : 1f;
            float ancho = MaxAnchoVisor;
            float alto = ancho / Mathf.Max(0.01f, proporcion);
            if (alto > MaxAltoVisor)
            {
                alto = MaxAltoVisor;
                ancho = alto * proporcion;
            }
            imagenVisor.rectTransform.sizeDelta = new Vector2(ancho, alto);
        }

        if (textoInteraccion != null)
            textoInteraccion.text = string.Empty;
        if (panelVisorPista != null)
            panelVisorPista.SetActive(true);
    }

    public void OcultarVisorPista()
    {
        if (panelVisorPista != null)
            panelVisorPista.SetActive(false);
    }

    public void ReiniciarEscena()
    {
        Time.timeScale = 1f;
        EstadoProgreso.Reiniciar();
        if (Application.CanStreamedLevelBeLoaded("Sector05_EscapeRoom"))
            SceneManager.LoadScene("Sector05_EscapeRoom");
        else
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    static string FormatearTiempo(float segundos)
    {
        int mins = Mathf.FloorToInt(segundos / 60f);
        int secs = Mathf.FloorToInt(segundos % 60f);
        return $"{mins:00}:{secs:00}";
    }
}
