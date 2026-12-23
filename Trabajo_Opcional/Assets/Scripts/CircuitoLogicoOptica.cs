using UnityEngine;

// Circuito de puertas lógicas (XOR, NOT, AND) en la Sala 2.
// Solución única: (X3, X2, X1, X0) = (0, 1, 0, 0) → OUT = 1 → revela código ASCII 0x44 (D).
public class CircuitoLogicoOptica : MonoBehaviour
{
    public BotonLogico[] entradas = new BotonLogico[4]; // 0:X3, 1:X2, 2:X1, 3:X0
    public Renderer[] indicadoresPuertas = new Renderer[3]; // 0:G1, 1:G2, 2:G3
    public TextMesh[] textosPuertas = new TextMesh[3];
    public Renderer indicadorSalida;
    public TextMesh textoSalida;
    public GestorEscapeRoom gestor;
    public AudioSinteticoEscape audioEscape;

    public bool Resuelto { get; private set; }

    MaterialPropertyBlock bloquePropiedades;

    static readonly int PropBaseColor = Shader.PropertyToID("_BaseColor");
    static readonly int PropColor = Shader.PropertyToID("_Color");
    static readonly int PropEmission = Shader.PropertyToID("_EmissionColor");

    void Awake()
    {
        bloquePropiedades = new MaterialPropertyBlock();
        if (gestor == null) gestor = FindFirstObjectByType<GestorEscapeRoom>();
        if (audioEscape == null) audioEscape = FindFirstObjectByType<AudioSinteticoEscape>();
    }

    void Start()
    {
        EvaluarInterno(false);
    }

    public void EvaluarCircuito()
    {
        EvaluarInterno(true);
    }

    public void ActualizarVisualEditor()
    {
        EvaluarInterno(false);
    }

    void EvaluarInterno(bool permitirResolucion)
    {
        if (entradas == null || entradas.Length < 4) return;
        if (entradas[0] == null || entradas[1] == null || entradas[2] == null || entradas[3] == null) return;

        bool x3 = entradas[0].valor;
        bool x2 = entradas[1].valor;
        bool x1 = entradas[2].valor;
        bool x0 = entradas[3].valor;

        bool g1 = x3 ^ x2;
        bool g2 = !x3 && !x1;
        bool g3 = x2 ^ x0;
        bool salida = g1 && g2 && g3;

        AplicarEstado(indicadoresPuertas != null && indicadoresPuertas.Length > 0 ? indicadoresPuertas[0] : null, g1);
        AplicarEstado(indicadoresPuertas != null && indicadoresPuertas.Length > 1 ? indicadoresPuertas[1] : null, g2);
        AplicarEstado(indicadoresPuertas != null && indicadoresPuertas.Length > 2 ? indicadoresPuertas[2] : null, g3);

        if (textosPuertas != null)
        {
            if (textosPuertas.Length > 0 && textosPuertas[0] != null)
                textosPuertas[0].text = $"G1: X3 XOR X2\n= {(g1 ? 1 : 0)}";
            if (textosPuertas.Length > 1 && textosPuertas[1] != null)
                textosPuertas[1].text = $"G2: NOT X3 & NOT X1\n= {(g2 ? 1 : 0)}";
            if (textosPuertas.Length > 2 && textosPuertas[2] != null)
                textosPuertas[2].text = $"G3: X2 XOR X0\n= {(g3 ? 1 : 0)}";
        }

        if (Resuelto)
        {
            AplicarEstado(indicadorSalida, true);
            if (textoSalida != null)
                textoSalida.text = "OUT = 1  ·  ASCII: 0x44";
            return;
        }

        AplicarEstado(indicadorSalida, salida);

        if (salida && permitirResolucion)
        {
            Resuelto = true;
            if (textoSalida != null)
                textoSalida.text = "OUT = 1  ·  ASCII: 0x44";
            if (audioEscape != null)
                audioEscape.ReproducirAbrir();
            if (gestor != null)
                gestor.NotificarCircuitoLogicoResuelto();
        }
        else if (textoSalida != null)
        {
            textoSalida.text = salida ? "OUT = 1  ·  ASCII: 0x44" : "OUT (G1 & G2 & G3) = 0  [BLOQUEADO]";
        }
    }

    void AplicarEstado(Renderer r, bool activo)
    {
        if (r == null) return;
        if (bloquePropiedades == null)
            bloquePropiedades = new MaterialPropertyBlock();

        Color colorBase = activo ? new Color(0.12f, 0.88f, 0.56f) : new Color(0.55f, 0.14f, 0.16f);
        Color colorEmision = colorBase * (activo ? 1.6f : 0.6f);

        r.GetPropertyBlock(bloquePropiedades);
        bloquePropiedades.SetColor(PropBaseColor, colorBase);
        bloquePropiedades.SetColor(PropColor, colorBase);
        bloquePropiedades.SetColor(PropEmission, colorEmision);
        r.SetPropertyBlock(bloquePropiedades);
    }
}
