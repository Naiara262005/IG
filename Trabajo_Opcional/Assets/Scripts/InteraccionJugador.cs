using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

// Gestiona el raycast central, el núcleo en mano, el escáner UV y los atajos (E, F, H).
public class InteraccionJugador : MonoBehaviour
{
    public Camera camara;
    public Transform manoIzquierda;
    public Transform manoDerecha;
    public GestorEscapeRoom gestor;
    public HudEscapeRoom hud;
    public AudioSinteticoEscape audioEscape;
    public float distanciaInteraccion = 4.6f;
    public LayerMask capasInteractuables = ~0;

    public NucleoEnergia NucleoEnMano { get; private set; }
    public EscanerUV EscanerEquipado { get; private set; }
    public IInteractuable ObjetivoActual { get; private set; }
    public string TextoObjetivoActual { get; private set; } = string.Empty;
    public bool VisorAbierto { get; private set; }

    JugadorPrimeraPersona jugador;
    int frameAperturaVisor = -1;

    void Awake()
    {
        jugador = GetComponent<JugadorPrimeraPersona>();
        if (camara == null) camara = GetComponentInChildren<Camera>();
        if (gestor == null) gestor = FindFirstObjectByType<GestorEscapeRoom>();
        if (hud == null) hud = FindFirstObjectByType<HudEscapeRoom>();
        if (audioEscape == null) audioEscape = FindFirstObjectByType<AudioSinteticoEscape>();
    }

    void Update()
    {
        if (jugador != null && !jugador.ControlActivo)
        {
            if (VisorAbierto) CerrarVisorPista();
            ObjetivoActual = null;
            TextoObjetivoActual = string.Empty;
            return;
        }

        if (VisorAbierto)
        {
            ObjetivoActual = null;
            TextoObjetivoActual = string.Empty;
            if (Time.frameCount > frameAperturaVisor && LeerCerrarVisor())
                CerrarVisorPista();
            return;
        }

        ActualizarObjetivo();

        if (LeerTeclaPista() && gestor != null)
            gestor.SolicitarPista();

        if (LeerAlternarUV() && EscanerEquipado != null)
            EscanerEquipado.AlternarLuz();

        if (jugador != null && !jugador.CursorBloqueado)
            return;

        if (NucleoEnMano != null && LeerSoltarNucleo())
        {
            SoltarNucleoEnMundo();
            return;
        }

        if (LeerInteractuar() && ObjetivoActual != null)
            ObjetivoActual.Interactuar(this);
    }

    void SoltarNucleoEnMundo()
    {
        if (NucleoEnMano == null) return;

        Vector3 destino = transform.position + Vector3.up * 0.01f;
        bool encontrado = false;

        if (camara != null)
        {
            Ray rayo = camara.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
            if (Physics.Raycast(rayo, out RaycastHit hit, 2.6f, capasInteractuables, QueryTriggerInteraction.Ignore) &&
                hit.normal.y > 0.7f)
            {
                destino = hit.point + Vector3.up * 0.01f;
                encontrado = true;
            }
        }

        if (!encontrado)
        {
            Vector3 origen = camara != null ? camara.transform.position : transform.position + Vector3.up * 1.4f;
            Vector3 adelante = camara != null ? camara.transform.forward : transform.forward;
            adelante.y = 0f;
            if (adelante.sqrMagnitude < 0.001f) adelante = transform.forward;
            adelante.Normalize();

            float distancia = 0.85f;
            if (Physics.Raycast(origen, adelante, out RaycastHit hitPared, distancia, capasInteractuables, QueryTriggerInteraction.Ignore))
                distancia = Mathf.Max(0.35f, hitPared.distance - 0.25f);

            Vector3 puntoAire = origen + adelante * distancia;
            if (Physics.Raycast(puntoAire, Vector3.down, out RaycastHit hitSuelo, 5f, capasInteractuables, QueryTriggerInteraction.Ignore))
                destino = hitSuelo.point + Vector3.up * 0.01f;
            else
                destino = new Vector3(puntoAire.x, 0.01f, puntoAire.z);
        }

        NucleoEnergia nucleo = SoltarNucleo();
        nucleo.SoltarEnMundo(destino, Quaternion.identity);
        if (audioEscape != null) audioEscape.ReproducirClick();
    }

    public void AbrirVisorPista(string titulo, Texture2D textura, Color tinte)
    {
        if (textura == null) return;
        if (hud == null) hud = FindFirstObjectByType<HudEscapeRoom>();
        if (hud == null) return;

        VisorAbierto = true;
        frameAperturaVisor = Time.frameCount;
        if (jugador != null) jugador.EstablecerEnVisor(true);
        hud.MostrarVisorPista(titulo, textura, tinte);
        if (audioEscape != null) audioEscape.ReproducirClick();
    }

    public void CerrarVisorPista()
    {
        if (!VisorAbierto) return;
        VisorAbierto = false;
        if (jugador != null) jugador.EstablecerEnVisor(false);
        if (hud != null) hud.OcultarVisorPista();
        if (audioEscape != null) audioEscape.ReproducirClick();
    }

    void ActualizarObjetivo()
    {
        ObjetivoActual = null;
        TextoObjetivoActual = string.Empty;

        if (camara == null) return;
        Ray rayo = camara.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        if (!Physics.Raycast(rayo, out RaycastHit hit, distanciaInteraccion, capasInteractuables))
            return;

        IInteractuable interactuable = hit.collider.GetComponentInParent<IInteractuable>();
        if (interactuable == null) return;

        string texto = interactuable.ObtenerTextoInteraccion(this);
        if (string.IsNullOrEmpty(texto)) return;

        ObjetivoActual = interactuable;
        TextoObjetivoActual = texto;
    }

    public bool CogerNucleo(NucleoEnergia nucleo)
    {
        if (nucleo == null || NucleoEnMano != null || manoIzquierda == null)
            return false;

        NucleoEnMano = nucleo;
        nucleo.TomarEnMano(manoIzquierda);
        if (audioEscape != null) audioEscape.ReproducirClick();
        return true;
    }

    public NucleoEnergia SoltarNucleo()
    {
        NucleoEnergia nucleo = NucleoEnMano;
        NucleoEnMano = null;
        return nucleo;
    }

    public void EquiparEscaner(EscanerUV escaner)
    {
        if (escaner == null || manoDerecha == null) return;
        EscanerEquipado = escaner;
        escaner.EquiparEnMano(manoDerecha);
        if (audioEscape != null) audioEscape.ReproducirEncajar();
        if (gestor != null) gestor.NotificarEscanerEquipado();
    }

    public void EquiparEscanerInicial(EscanerUV escaner)
    {
        if (escaner == null || manoDerecha == null) return;
        EscanerEquipado = escaner;
        escaner.EquiparInicial(manoDerecha, false);
    }

    public void AccionInteractuar()
    {
        if (jugador != null && !jugador.ControlActivo) return;
        if (VisorAbierto)
        {
            CerrarVisorPista();
            return;
        }
        if (ObjetivoActual != null)
            ObjetivoActual.Interactuar(this);
    }

    public void AccionInteractuarEnPantalla(Vector2 posPantalla)
    {
        if (jugador != null && !jugador.ControlActivo) return;
        if (VisorAbierto)
        {
            CerrarVisorPista();
            return;
        }

        if (camara != null)
        {
            Ray rayo = camara.ScreenPointToRay(posPantalla);
            if (Physics.Raycast(rayo, out RaycastHit hit, distanciaInteraccion + 0.6f, capasInteractuables))
            {
                IInteractuable tocado = hit.collider.GetComponentInParent<IInteractuable>();
                if (tocado != null && !string.IsNullOrEmpty(tocado.ObtenerTextoInteraccion(this)))
                {
                    tocado.Interactuar(this);
                    return;
                }
            }
        }

        if (ObjetivoActual != null)
            ObjetivoActual.Interactuar(this);
    }

    public void AccionAlternarUV()
    {
        if (jugador != null && !jugador.ControlActivo) return;
        if (!VisorAbierto && EscanerEquipado != null)
            EscanerEquipado.AlternarLuz();
    }

    public void AccionSoltarNucleo()
    {
        if (jugador != null && !jugador.ControlActivo) return;
        if (!VisorAbierto && NucleoEnMano != null)
            SoltarNucleoEnMundo();
    }

    public void AccionPedirPista()
    {
        if (jugador != null && !jugador.ControlActivo) return;
        if (!VisorAbierto && gestor != null)
            gestor.SolicitarPista();
    }

    static bool LeerInteractuar()
    {
        if (Application.isMobilePlatform) return false;
#if ENABLE_INPUT_SYSTEM
        Keyboard teclado = Keyboard.current;
        Mouse raton = Mouse.current;
        bool e = teclado != null && teclado.eKey.wasPressedThisFrame;
        bool clic = raton != null && raton.leftButton.wasPressedThisFrame;
        return e || clic;
#else
        return Input.GetKeyDown(KeyCode.E) || Input.GetMouseButtonDown(0);
#endif
    }

    static bool LeerAlternarUV()
    {
        if (Application.isMobilePlatform) return false;
#if ENABLE_INPUT_SYSTEM
        Keyboard teclado = Keyboard.current;
        Mouse raton = Mouse.current;
        bool f = teclado != null && teclado.fKey.wasPressedThisFrame;
        bool clicDer = raton != null && raton.rightButton.wasPressedThisFrame;
        return f || clicDer;
#else
        return Input.GetKeyDown(KeyCode.F) || Input.GetMouseButtonDown(1);
#endif
    }

    static bool LeerTeclaPista()
    {
#if ENABLE_INPUT_SYSTEM
        Keyboard teclado = Keyboard.current;
        return teclado != null && teclado.hKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.H);
#endif
    }

    static bool LeerSoltarNucleo()
    {
#if ENABLE_INPUT_SYSTEM
        Keyboard teclado = Keyboard.current;
        return teclado != null && teclado.qKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.Q);
#endif
    }

    static bool LeerCerrarVisor()
    {
#if ENABLE_INPUT_SYSTEM
        Keyboard teclado = Keyboard.current;
        Mouse raton = Mouse.current;
        Touchscreen tactil = Touchscreen.current;
        bool esc = teclado != null && teclado.escapeKey.wasPressedThisFrame;
        bool e = teclado != null && teclado.eKey.wasPressedThisFrame;
        bool clic = raton != null && raton.leftButton.wasPressedThisFrame;
        bool toque = tactil != null && tactil.primaryTouch.press.wasPressedThisFrame;
        return esc || e || clic || toque;
#else
        bool toque = Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began;
        return Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.E) || Input.GetMouseButtonDown(0) || toque;
#endif
    }
}
