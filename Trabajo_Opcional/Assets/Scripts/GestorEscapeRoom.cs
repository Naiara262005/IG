using UnityEngine;
using UnityEngine.SceneManagement;

public enum FaseEscapeRoom
{
    CajaBinaria,
    Pedestales,
    EscanerUV,
    TecladoSalida,
    Sala2_EscudoOptico,
    Sala2_EspejosLaser,
    Sala3_Reactor,
    Escapado
}

// Coordina las 3 salas del complejo Sector 05, cronómetro por sala, luces y pistas progresivas (H).
public class GestorEscapeRoom : MonoBehaviour
{
    public int numeroSala = 1;
    public bool empezarConEscanerUV;
    public EscanerUV escanerInicial;
    public JugadorPrimeraPersona jugador;
    public HudEscapeRoom hud;
    public Light[] lucesSala;
    public Light[] lucesAlerta;
    public Light[] lucesAlertaSala2;
    public Light[] lucesAlertaSala3;
    public Color colorLuzAlertaInicial = new Color(1.0f, 0.25f, 0.22f);
    public Color colorLuzEnergia = new Color(0.55f, 0.85f, 1.0f);
    public Color colorLuzVictoria = new Color(0.35f, 1.0f, 0.58f);

    public FaseEscapeRoom FaseActual { get; private set; } = FaseEscapeRoom.CajaBinaria;
    public int SalaActual { get; private set; } = 1;
    public float TiempoTranscurrido { get; private set; }
    public float TiempoSala1 { get; private set; }
    public float TiempoSala2 { get; private set; }
    public float TiempoSala3 { get; private set; }
    public bool Completado { get; private set; }

    bool cajaAbierta;
    bool energiaRestaurada;
    bool escanerEquipado;
    bool puertaSala1Abierta;
    bool circuitoLogicoResuelto;
    bool escudoOpticoAbierto;
    bool opticaResuelta;
    bool reactorEstabilizado;
    float marcaInicioSala;
    int nivelPistaFase;

    void Awake()
    {
        if (jugador == null) jugador = FindFirstObjectByType<JugadorPrimeraPersona>();
        if (hud == null) hud = FindFirstObjectByType<HudEscapeRoom>();

        SalaActual = Mathf.Clamp(numeroSala, 1, 3);
        if (SalaActual == 1)
        {
            FaseActual = FaseEscapeRoom.CajaBinaria;
            TiempoTranscurrido = 0f;
        }
        else if (SalaActual == 2)
        {
            FaseActual = FaseEscapeRoom.Sala2_EscudoOptico;
            TiempoSala1 = EstadoProgreso.TiempoSala1;
            TiempoTranscurrido = TiempoSala1;
        }
        else
        {
            FaseActual = FaseEscapeRoom.Sala3_Reactor;
            TiempoSala1 = EstadoProgreso.TiempoSala1;
            TiempoSala2 = EstadoProgreso.TiempoSala2;
            TiempoTranscurrido = TiempoSala1 + TiempoSala2;
        }
        marcaInicioSala = TiempoTranscurrido;

        AplicarColorLuces(lucesAlerta, colorLuzAlertaInicial, 1.1f);
        AplicarColorLuces(lucesAlertaSala2, colorLuzAlertaInicial, 1.1f);
        AplicarColorLuces(lucesAlertaSala3, colorLuzAlertaInicial, 1.15f);
    }

    void Start()
    {
        if ((empezarConEscanerUV || EstadoProgreso.EscanerUVAdquirido) && escanerInicial != null && jugador != null)
        {
            InteraccionJugador interaccion = jugador.GetComponent<InteraccionJugador>();
            if (interaccion != null && interaccion.EscanerEquipado == null)
                interaccion.EquiparEscanerInicial(escanerInicial);
        }

        if (hud != null)
        {
            if (SalaActual == 1)
                hud.MostrarMensaje("Sala 1/3 · Restaura la energía auxiliar con los 3 núcleos. Pulsa [H] para pista.", 6.5f);
            else if (SalaActual == 2)
                hud.MostrarMensaje("Sala 2/3 · Calibración Óptica: baja el escudo y guía el láser al receptor. ([F] Escáner UV)", 6.5f);
            else
                hud.MostrarMensaje("Sala 3/3 · Núcleo Central: estabiliza las 4 consolas en el orden correcto. ([F] Escáner UV)", 6.5f);
        }
    }

    void Update()
    {
        if (!Completado)
            TiempoTranscurrido += Time.deltaTime;
    }

    public void NotificarCajaAbierta()
    {
        if (cajaAbierta) return;
        cajaAbierta = true;
        if (FaseActual == FaseEscapeRoom.CajaBinaria)
        {
            FaseActual = FaseEscapeRoom.Pedestales;
            nivelPistaFase = 0;
        }
        if (hud != null)
            hud.MostrarMensaje("Caja auxiliar desbloqueada: ya puedes coger el Núcleo Amarillo.", 4.5f);
    }

    public void NotificarEnergiaRestaurada()
    {
        if (energiaRestaurada) return;
        energiaRestaurada = true;
        FaseActual = FaseEscapeRoom.EscanerUV;
        nivelPistaFase = 0;

        AplicarColorLuces(lucesAlerta, colorLuzEnergia, 1.35f);
        if (lucesSala != null)
        {
            for (int i = 0; i < lucesSala.Length; i++)
            {
                if (lucesSala[i] != null)
                    lucesSala[i].intensity *= 1.25f;
            }
        }

        if (hud != null)
            hud.MostrarMensaje("Energía restaurada. La vitrina del Escáner UV y el teclado están activos.", 5.5f);
    }

    public void NotificarEscanerEquipado()
    {
        if (escanerEquipado) return;
        escanerEquipado = true;
        if (energiaRestaurada && !puertaSala1Abierta)
        {
            FaseActual = FaseEscapeRoom.TecladoSalida;
            nivelPistaFase = 0;
        }

        if (hud != null)
            hud.MostrarMensaje("Escáner UV equipado. Pulsa [F] o clic derecho para usarlo (te servirá en las 3 salas).", 6f);
    }

    public void NotificarPuertaDesbloqueada()
    {
        if (puertaSala1Abierta) return;
        puertaSala1Abierta = true;
        AplicarColorLuces(lucesAlerta, colorLuzVictoria, 1.55f);
        if (hud != null)
            hud.MostrarMensaje("Acceso liberado. Avanza por el pasillo hacia la Sala 2: Calibración Óptica.", 5.5f);
    }

    public void NotificarEntradaSala(int sala)
    {
        if (sala <= SalaActual || Completado) return;

        if (SalaActual == 1 && sala == 2)
        {
            TiempoSala1 = TiempoTranscurrido - marcaInicioSala;
            EstadoProgreso.TiempoSala1 = TiempoSala1;
            marcaInicioSala = TiempoTranscurrido;
            SalaActual = 2;
            FaseActual = escudoOpticoAbierto ? FaseEscapeRoom.Sala2_EspejosLaser : FaseEscapeRoom.Sala2_EscudoOptico;
            nivelPistaFase = 0;
            if (hud != null)
                hud.MostrarMensaje("Sala 2/3 · Calibración Óptica: baja el escudo y guía el láser al receptor.", 6f);
        }
        else if (SalaActual == 2 && sala == 3)
        {
            TiempoSala2 = TiempoTranscurrido - marcaInicioSala;
            EstadoProgreso.TiempoSala2 = TiempoSala2;
            marcaInicioSala = TiempoTranscurrido;
            SalaActual = 3;
            FaseActual = FaseEscapeRoom.Sala3_Reactor;
            nivelPistaFase = 0;
            if (hud != null)
                hud.MostrarMensaje("Sala 3/3 · Núcleo Central: estabiliza las 4 consolas en el orden correcto.", 6f);
        }
    }

    public void NotificarCircuitoLogicoResuelto()
    {
        if (circuitoLogicoResuelto) return;
        circuitoLogicoResuelto = true;
        if (hud != null)
            hud.MostrarMensaje("Circuito lógico estabilizado (SALIDA = 1): código ASCII 0x44. Consulta la tabla UV en la columna.", 6.5f);
    }

    public void NotificarEscudoOpticoAbierto()
    {
        if (escudoOpticoAbierto) return;
        escudoOpticoAbierto = true;
        if (FaseActual == FaseEscapeRoom.Sala2_EscudoOptico)
        {
            FaseActual = FaseEscapeRoom.Sala2_EspejosLaser;
            nivelPistaFase = 0;
        }
        AplicarColorLuces(lucesAlertaSala2, colorLuzEnergia, 1.35f);
        if (hud != null)
            hud.MostrarMensaje("Escudo del receptor replegado. Ahora alinea los 4 espejos para completar el circuito láser.", 5.5f);
    }

    public void NotificarOpticaResuelta()
    {
        if (opticaResuelta) return;
        opticaResuelta = true;
        AplicarColorLuces(lucesAlertaSala2, colorLuzVictoria, 1.6f);
        if (hud != null)
            hud.MostrarMensaje("Receptor cargado. Avanza por el pasillo hacia la Sala 3: Núcleo Central.", 5.5f);
    }

    public void NotificarErrorReactor()
    {
        if (hud != null)
            hud.MostrarMensaje("Sobrecarga del reactor: orden incorrecto. Secuencia reiniciada.", 4.0f);
    }

    public void NotificarReactorEstabilizado()
    {
        if (reactorEstabilizado) return;
        reactorEstabilizado = true;
        AplicarColorLuces(lucesAlertaSala3, colorLuzVictoria, 1.85f);
        if (hud != null)
            hud.MostrarMensaje("¡Núcleo estabilizado! Compuerta exterior abierta: sal hacia la plataforma.", 6f);
    }

    public void AvanzarASiguienteEscena(string nombreEscena)
    {
        if (SalaActual == 1)
        {
            TiempoSala1 = TiempoTranscurrido - marcaInicioSala;
            EstadoProgreso.TiempoSala1 = TiempoSala1;
        }
        else if (SalaActual == 2)
        {
            TiempoSala2 = TiempoTranscurrido - marcaInicioSala;
            EstadoProgreso.TiempoSala2 = TiempoSala2;
        }
        EstadoProgreso.EscanerUVAdquirido = true;
        Time.timeScale = 1f;
        SceneManager.LoadScene(nombreEscena);
    }

    public void CompletarEscape()
    {
        if (Completado) return;
        Completado = true;
        if (SalaActual == 3)
        {
            TiempoSala3 = TiempoTranscurrido - marcaInicioSala;
            EstadoProgreso.TiempoSala3 = TiempoSala3;
        }
        else if (SalaActual == 2)
        {
            TiempoSala2 = TiempoTranscurrido - marcaInicioSala;
            EstadoProgreso.TiempoSala2 = TiempoSala2;
        }
        else
        {
            TiempoSala1 = TiempoTranscurrido - marcaInicioSala;
            EstadoProgreso.TiempoSala1 = TiempoSala1;
        }

        FaseActual = FaseEscapeRoom.Escapado;

        if (jugador != null)
            jugador.EstablecerControlActivo(false);

        if (hud != null)
            hud.MostrarVictoria(TiempoTranscurrido, EstadoProgreso.TiempoSala1, EstadoProgreso.TiempoSala2, EstadoProgreso.TiempoSala3);
    }

    public void SolicitarPista()
    {
        if (Completado || hud == null) return;

        string mensaje;
        switch (FaseActual)
        {
            case FaseEscapeRoom.CajaBinaria:
                mensaje = nivelPistaFase == 0
                    ? "Pista: Lee el informe sobre la mesa y mira el número del cartel sobre la puerta."
                    : "Pista 2: Cámara 05 en binario de 3 bits es 1 - 0 - 1 (encendido, apagado, encendido).";
                break;
            case FaseEscapeRoom.Pedestales:
                mensaje = nivelPistaFase == 0
                    ? "Pista: Busca el tercer núcleo tras las cajas y cruza el informe con la pantalla de niveles de carga."
                    : "Pista 2: △ (media) = Cian, ○ (máxima) = Magenta, □ (mínima) = Amarillo.";
                break;
            case FaseEscapeRoom.EscanerUV:
                mensaje = nivelPistaFase == 0
                    ? "Pista: La vitrina del Escáner UV está abierta en la pared Este. ¡Cógelo!"
                    : "Pista 2: Pulsa [F] o clic derecho para encenderlo y alumbra paredes y techo.";
                break;
            case FaseEscapeRoom.TecladoSalida:
                mensaje = nivelPistaFase == 0
                    ? "Pista: Busca las 4 pistas UV (incluyendo el techo) y ordénalas por vértices: △ → □ → ⬠ → ⬡."
                    : "Pista 2: Monitores (3), techo VII (7), 5-3 (2) y suma 3+2 (5) → código 3725.";
                break;
            case FaseEscapeRoom.Sala2_EscudoOptico:
                mensaje = nivelPistaFase == 0
                    ? "Pista: Lee el informe óptico, mira hacia dónde apunta el espejo dañado, resuelve el circuito lógico de la pared Este y escanea con UV la columna central."
                    : "Pista 2: Espejo dañado → B. Circuito lógico (0 1 0 0) → 0x44 = D en la tabla ASCII UV. Activa solo B y D.";
                break;
            case FaseEscapeRoom.Sala2_EspejosLaser:
                mensaje = nivelPistaFase == 0
                    ? "Pista: Gira cada uno de los 4 espejos en pasos de 45° para rodear las columnas centrales en zigzag hasta el receptor."
                    : "Pista 2: El haz debe ir: emisor → espejo Sureste (hacia Norte) → Noreste (hacia Oeste) → Oeste (hacia Norte) → Noroeste (hacia Este al receptor).";
                break;
            default:
                mensaje = nivelPistaFase == 0
                    ? "Pista: Observa qué color tiene cada anillo del reactor, lee el informe y escanea con UV la base frontal del reactor."
                    : "Pista 2: Anillo grande = Morado (1.º), intermedio = Azul (2.º), pequeño = Verde (3.º), sin anillo = Amarillo (4.º).";
                break;
        }

        nivelPistaFase = Mathf.Min(nivelPistaFase + 1, 1);
        hud.MostrarMensaje(mensaje, 7.5f);
    }

    static void AplicarColorLuces(Light[] luces, Color color, float intensidad)
    {
        if (luces == null) return;
        for (int i = 0; i < luces.Length; i++)
        {
            if (luces[i] == null) continue;
            luces[i].color = color;
            luces[i].intensity = intensidad;
        }
    }
}
