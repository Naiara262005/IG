using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Genera controles táctiles automáticos en móvil:
// joystick izquierdo, toque directo en pantalla para interactuar y arrastrar para mirar.
public class ControlesTactilesMovil : MonoBehaviour
{
    public bool forzarEnEditor;
    public JugadorPrimeraPersona jugador;
    public InteraccionJugador interaccion;

    GameObject raizControles;
    GameObject objBotonUV;
    Image imagenBotonUV;
    GameObject objBotonSoltar;
    Texture2D texCirculo;
    Texture2D texAnillo;
    Sprite spriteCirculo;
    Sprite spriteAnillo;
    bool activoEnEstaPlataforma;

    static readonly Color ColorUVEncendido = new Color(0.62f, 0.26f, 0.98f, 0.92f);
    static readonly Color ColorUVApagado = new Color(0.24f, 0.20f, 0.36f, 0.72f);

    void Awake()
    {
        activoEnEstaPlataforma = Application.isMobilePlatform || forzarEnEditor;
        if (!activoEnEstaPlataforma) return;

        if (Application.isMobilePlatform)
        {
            Screen.autorotateToPortrait = false;
            Screen.autorotateToPortraitUpsideDown = false;
            Screen.autorotateToLandscapeLeft = true;
            Screen.autorotateToLandscapeRight = true;
            Screen.orientation = ScreenOrientation.LandscapeLeft;
        }

        if (jugador == null) jugador = FindFirstObjectByType<JugadorPrimeraPersona>();
        if (interaccion == null) interaccion = FindFirstObjectByType<InteraccionJugador>();

        ConstruirControlesUI();
    }

    void Update()
    {
        if (!activoEnEstaPlataforma || raizControles == null) return;

        bool mostrar = jugador != null && jugador.ControlActivo && (interaccion == null || !interaccion.VisorAbierto);
        if (raizControles.activeSelf != mostrar)
        {
            raizControles.SetActive(mostrar);
            if (!mostrar && jugador != null)
                jugador.entradaMovimientoMovil = Vector2.zero;
        }

        if (!mostrar || interaccion == null) return;

        if (objBotonUV != null)
        {
            bool tieneUV = interaccion.EscanerEquipado != null;
            if (objBotonUV.activeSelf != tieneUV)
                objBotonUV.SetActive(tieneUV);
            if (tieneUV && imagenBotonUV != null)
                imagenBotonUV.color = interaccion.EscanerEquipado.Encendido ? ColorUVEncendido : ColorUVApagado;
        }

        if (objBotonSoltar != null)
        {
            bool llevaNucleo = interaccion.NucleoEnMano != null;
            if (objBotonSoltar.activeSelf != llevaNucleo)
                objBotonSoltar.SetActive(llevaNucleo);
        }
    }

    void OnDestroy()
    {
        if (spriteCirculo != null) Destroy(spriteCirculo);
        if (spriteAnillo != null) Destroy(spriteAnillo);
        if (texCirculo != null) Destroy(texCirculo);
        if (texAnillo != null) Destroy(texAnillo);
    }

    void ConstruirControlesUI()
    {
        Canvas canvas = GetComponentInParent<Canvas>();
        Transform padre = canvas != null ? canvas.transform : transform;

        spriteCirculo = CrearSpriteCirculo(128, false, out texCirculo);
        spriteAnillo = CrearSpriteCirculo(128, true, out texAnillo);

        Font fuente = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (fuente == null) fuente = Resources.GetBuiltinResource<Font>("Arial.ttf");

        raizControles = new GameObject("ControlesMovilRoot");
        RectTransform rtRoot = raizControles.AddComponent<RectTransform>();
        rtRoot.SetParent(padre, false);
        rtRoot.anchorMin = Vector2.zero;
        rtRoot.anchorMax = Vector2.one;
        rtRoot.offsetMin = Vector2.zero;
        rtRoot.offsetMax = Vector2.zero;

        // Colocar debajo de PanelVisorPista y PanelVictoria para que siempre queden por encima
        int siblingIdx = padre.childCount;
        Transform panelVisor = padre.Find("PanelVisorPista");
        if (panelVisor != null) siblingIdx = Mathf.Min(siblingIdx, panelVisor.GetSiblingIndex());
        Transform panelVic = padre.Find("PanelVictoria");
        if (panelVic != null) siblingIdx = Mathf.Min(siblingIdx, panelVic.GetSiblingIndex());
        raizControles.transform.SetSiblingIndex(siblingIdx);

        // 1. Área de pantalla completa: arrastrar para girar cámara, toque rápido para interactuar
        GameObject zonaMirada = new GameObject("ZonaMirada");
        RectTransform rtMirada = zonaMirada.AddComponent<RectTransform>();
        rtMirada.SetParent(raizControles.transform, false);
        rtMirada.anchorMin = Vector2.zero;
        rtMirada.anchorMax = Vector2.one;
        rtMirada.offsetMin = Vector2.zero;
        rtMirada.offsetMax = Vector2.zero;
        Image imgMirada = zonaMirada.AddComponent<Image>();
        imgMirada.color = new Color(0f, 0f, 0f, 0f);
        imgMirada.raycastTarget = true;
        ZonaMiradaTactil compMirada = zonaMirada.AddComponent<ZonaMiradaTactil>();
        compMirada.jugador = jugador;
        compMirada.interaccion = interaccion;

        // 2. Joystick virtual en la esquina inferior izquierda (por encima de ZonaMirada)
        GameObject joyBase = new GameObject("JoystickFondo");
        RectTransform rtJoyBase = joyBase.AddComponent<RectTransform>();
        rtJoyBase.SetParent(raizControles.transform, false);
        rtJoyBase.anchorMin = Vector2.zero;
        rtJoyBase.anchorMax = Vector2.zero;
        rtJoyBase.pivot = new Vector2(0.5f, 0.5f);
        rtJoyBase.anchoredPosition = new Vector2(195f, 195f);
        rtJoyBase.sizeDelta = new Vector2(240f, 240f);
        Image imgJoyBase = joyBase.AddComponent<Image>();
        imgJoyBase.sprite = spriteAnillo;
        imgJoyBase.color = new Color(0.18f, 0.85f, 1f, 0.42f);
        imgJoyBase.raycastTarget = true;

        GameObject joyKnob = new GameObject("JoystickPalanca");
        RectTransform rtKnob = joyKnob.AddComponent<RectTransform>();
        rtKnob.SetParent(joyBase.transform, false);
        rtKnob.anchorMin = new Vector2(0.5f, 0.5f);
        rtKnob.anchorMax = new Vector2(0.5f, 0.5f);
        rtKnob.pivot = new Vector2(0.5f, 0.5f);
        rtKnob.anchoredPosition = Vector2.zero;
        rtKnob.sizeDelta = new Vector2(104f, 104f);
        Image imgKnob = joyKnob.AddComponent<Image>();
        imgKnob.sprite = spriteCirculo;
        imgKnob.color = new Color(0.28f, 0.92f, 1f, 0.78f);
        imgKnob.raycastTarget = false;

        JoystickVirtualTactil compJoy = joyBase.AddComponent<JoystickVirtualTactil>();
        compJoy.fondo = rtJoyBase;
        compJoy.palanca = rtKnob;
        compJoy.jugador = jugador;
        compJoy.radioMaximo = 86f;

        // 3. Botón UV (visible al adquirir el escáner)
        objBotonUV = CrearBotonCircular(
            "BotonUV",
            raizControles.transform,
            fuente,
            new Vector2(1f, 0f),
            new Vector2(-125f, 150f),
            new Vector2(132f, 132f),
            "UV",
            30,
            ColorUVApagado,
            out imagenBotonUV);
        objBotonUV.GetComponent<Button>().onClick.AddListener(() =>
        {
            if (interaccion != null) interaccion.AccionAlternarUV();
        });
        objBotonUV.SetActive(false);

        // 4. Botón SOLTAR (visible al llevar un núcleo)
        objBotonSoltar = CrearBotonCircular(
            "BotonSoltar",
            raizControles.transform,
            fuente,
            new Vector2(1f, 0f),
            new Vector2(-125f, 305f),
            new Vector2(132f, 132f),
            "SOLTAR",
            22,
            new Color(0.92f, 0.56f, 0.14f, 0.88f),
            out _);
        objBotonSoltar.GetComponent<Button>().onClick.AddListener(() =>
        {
            if (interaccion != null) interaccion.AccionSoltarNucleo();
        });
        objBotonSoltar.SetActive(false);

        // 5. Botón PISTA (arriba a la derecha)
        GameObject btnPista = new GameObject("BotonPista");
        RectTransform rtPista = btnPista.AddComponent<RectTransform>();
        rtPista.SetParent(raizControles.transform, false);
        rtPista.anchorMin = new Vector2(1f, 1f);
        rtPista.anchorMax = new Vector2(1f, 1f);
        rtPista.pivot = new Vector2(0.5f, 0.5f);
        rtPista.anchoredPosition = new Vector2(-105f, -105f);
        rtPista.sizeDelta = new Vector2(136f, 68f);
        Image imgPista = btnPista.AddComponent<Image>();
        imgPista.color = new Color(0.10f, 0.22f, 0.34f, 0.82f);
        Button compPista = btnPista.AddComponent<Button>();
        compPista.onClick.AddListener(() =>
        {
            if (interaccion != null) interaccion.AccionPedirPista();
        });
        CrearEtiquetaBoton(btnPista.transform, fuente, "PISTA", 24);
    }

    GameObject CrearBotonCircular(
        string nombre,
        Transform padre,
        Font fuente,
        Vector2 anchor,
        Vector2 pos,
        Vector2 size,
        string etiqueta,
        int fontSize,
        Color color,
        out Image imagenOut)
    {
        GameObject obj = new GameObject(nombre);
        RectTransform rt = obj.AddComponent<RectTransform>();
        rt.SetParent(padre, false);
        rt.anchorMin = anchor;
        rt.anchorMax = anchor;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;

        Image img = obj.AddComponent<Image>();
        img.sprite = spriteCirculo;
        img.color = color;
        imagenOut = img;

        obj.AddComponent<Button>().targetGraphic = img;
        CrearEtiquetaBoton(obj.transform, fuente, etiqueta, fontSize);
        return obj;
    }

    static void CrearEtiquetaBoton(Transform padre, Font fuente, string texto, int fontSize)
    {
        GameObject lblObj = new GameObject("Etiqueta");
        RectTransform rt = lblObj.AddComponent<RectTransform>();
        rt.SetParent(padre, false);
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        Text txt = lblObj.AddComponent<Text>();
        txt.font = fuente;
        txt.text = texto;
        txt.fontSize = fontSize;
        txt.fontStyle = FontStyle.Bold;
        txt.alignment = TextAnchor.MiddleCenter;
        txt.color = Color.white;
        txt.raycastTarget = false;
    }

    static Sprite CrearSpriteCirculo(int tam, bool soloAnillo, out Texture2D textura)
    {
        textura = new Texture2D(tam, tam, TextureFormat.RGBA32, false);
        textura.wrapMode = TextureWrapMode.Clamp;
        float centro = (tam - 1) * 0.5f;
        float radio = tam * 0.46f;
        float grosorAnillo = tam * 0.08f;

        Color32[] pixeles = new Color32[tam * tam];
        for (int y = 0; y < tam; y++)
        {
            for (int x = 0; x < tam; x++)
            {
                float dx = x - centro;
                float dy = y - centro;
                float dist = Mathf.Sqrt(dx * dx + dy * dy);
                float alfa;
                if (soloAnillo)
                {
                    float bordeExt = Mathf.Clamp01((radio - dist) / 2.2f);
                    float bordeInt = Mathf.Clamp01((dist - (radio - grosorAnillo)) / 2.2f);
                    float rellenoSuave = dist < (radio - grosorAnillo) ? 0.22f : 0f;
                    alfa = Mathf.Max(bordeExt * bordeInt, rellenoSuave);
                }
                else
                {
                    alfa = Mathf.Clamp01((radio - dist) / 2.2f);
                }
                pixeles[y * tam + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(alfa * 255f));
            }
        }
        textura.SetPixels32(pixeles);
        textura.Apply();

        return Sprite.Create(textura, new Rect(0, 0, tam, tam), new Vector2(0.5f, 0.5f));
    }
}

public class JoystickVirtualTactil : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    public RectTransform fondo;
    public RectTransform palanca;
    public JugadorPrimeraPersona jugador;
    public float radioMaximo = 86f;

    int pointerIdActivo = -1;

    public void OnPointerDown(PointerEventData eventData)
    {
        if (pointerIdActivo != -1) return;
        pointerIdActivo = eventData.pointerId;
        ActualizarJoystick(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (eventData.pointerId != pointerIdActivo) return;
        ActualizarJoystick(eventData);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (eventData.pointerId != pointerIdActivo) return;
        Reiniciar();
    }

    void OnDisable()
    {
        Reiniciar();
    }

    void ActualizarJoystick(PointerEventData eventData)
    {
        if (fondo == null || palanca == null) return;
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(fondo, eventData.position, eventData.pressEventCamera, out Vector2 puntoLocal))
            return;

        Vector2 limitado = Vector2.ClampMagnitude(puntoLocal, radioMaximo);
        palanca.anchoredPosition = limitado;

        if (jugador != null)
            jugador.entradaMovimientoMovil = limitado / Mathf.Max(1f, radioMaximo);
    }

    void Reiniciar()
    {
        pointerIdActivo = -1;
        if (palanca != null) palanca.anchoredPosition = Vector2.zero;
        if (jugador != null) jugador.entradaMovimientoMovil = Vector2.zero;
    }
}

public class ZonaMiradaTactil : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    public JugadorPrimeraPersona jugador;
    public InteraccionJugador interaccion;

    int pointerIdActivo = -1;
    float tiempoInicio;
    float distanciaTotal;

    public void OnPointerDown(PointerEventData eventData)
    {
        if (pointerIdActivo != -1) return;
        pointerIdActivo = eventData.pointerId;
        tiempoInicio = Time.unscaledTime;
        distanciaTotal = 0f;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (eventData.pointerId != pointerIdActivo) return;
        distanciaTotal += eventData.delta.magnitude;
        if (jugador != null)
            jugador.AcumularMiradaMovil(eventData.delta);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (eventData.pointerId != pointerIdActivo) return;
        pointerIdActivo = -1;

        float umbralTap = Mathf.Max(24f, Screen.dpi > 0f ? Screen.dpi * 0.14f : 30f);
        if (distanciaTotal <= umbralTap && (Time.unscaledTime - tiempoInicio) <= 0.38f && interaccion != null)
            interaccion.AccionInteractuarEnPantalla(eventData.position);
    }

    void OnDisable()
    {
        pointerIdActivo = -1;
    }
}
