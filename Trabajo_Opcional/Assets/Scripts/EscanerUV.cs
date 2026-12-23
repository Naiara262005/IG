using UnityEngine;

// Escáner/Linterna UV que actualiza los uniforms globales consumidos por UVRevealURP.shader.
public class EscanerUV : MonoBehaviour, IInteractuable
{
    public Light luzUV;
    public Transform origenHaz;
    public float rango = 7.5f;
    public float anguloCono = 38f;
    public AudioSinteticoEscape audioEscape;

    public bool Equipado { get; private set; }
    public bool Encendido { get; private set; }

    bool interactuable = true;
    Collider[] colliders;

    static readonly int GlobalPos = Shader.PropertyToID("_UVLightPos");
    static readonly int GlobalDir = Shader.PropertyToID("_UVLightDir");
    static readonly int GlobalCosAngle = Shader.PropertyToID("_UVLightCosAngle");
    static readonly int GlobalRange = Shader.PropertyToID("_UVLightRange");
    static readonly int GlobalActive = Shader.PropertyToID("_UVLightActive");

    void Awake()
    {
        colliders = GetComponentsInChildren<Collider>(true);
        if (audioEscape == null) audioEscape = FindFirstObjectByType<AudioSinteticoEscape>();

        if (luzUV != null)
        {
            luzUV.type = LightType.Spot;
            luzUV.range = rango;
            luzUV.spotAngle = anguloCono;
            luzUV.enabled = false;
        }

        DesactivarUniformsUV();
    }

    void LateUpdate()
    {
        if (!Equipado || !Encendido)
        {
            Shader.SetGlobalFloat(GlobalActive, 0f);
            return;
        }

        Transform emisor = origenHaz != null ? origenHaz : (luzUV != null ? luzUV.transform : transform);
        float cosHalf = Mathf.Cos(anguloCono * 0.5f * Mathf.Deg2Rad);

        Shader.SetGlobalVector(GlobalPos, emisor.position);
        Shader.SetGlobalVector(GlobalDir, emisor.forward);
        Shader.SetGlobalFloat(GlobalCosAngle, cosHalf);
        Shader.SetGlobalFloat(GlobalRange, rango);
        Shader.SetGlobalFloat(GlobalActive, 1f);
    }

    void OnDisable() => DesactivarUniformsUV();
    void OnDestroy() => DesactivarUniformsUV();

    public void EstablecerInteractuable(bool valor)
    {
        interactuable = valor;
        if (colliders == null)
            colliders = GetComponentsInChildren<Collider>(true);

        for (int i = 0; i < colliders.Length; i++)
        {
            if (colliders[i] != null)
                colliders[i].enabled = valor && !Equipado;
        }
    }

    public string ObtenerTextoInteraccion(InteraccionJugador jugador)
    {
        if (!interactuable || Equipado) return string.Empty;
        return "[Clic / E] Coger Escáner UV";
    }

    public void Interactuar(InteraccionJugador jugador)
    {
        if (!interactuable || Equipado || jugador == null) return;
        jugador.EquiparEscaner(this);
    }

    public void EquiparEnMano(Transform anclaje)
    {
        EquiparInicial(anclaje, true);
    }

    public void EquiparInicial(Transform anclaje, bool encendidoInicial)
    {
        Equipado = true;
        interactuable = false;
        EstablecerInteractuable(false);

        transform.SetParent(anclaje, false);
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;

        Encendido = encendidoInicial;
        if (luzUV != null)
            luzUV.enabled = encendidoInicial;

        if (!encendidoInicial)
            Shader.SetGlobalFloat(GlobalActive, 0f);
    }

    public void AlternarLuz()
    {
        if (!Equipado) return;
        Encendido = !Encendido;
        if (luzUV != null)
            luzUV.enabled = Encendido;

        if (!Encendido)
            Shader.SetGlobalFloat(GlobalActive, 0f);

        if (audioEscape != null)
            audioEscape.ReproducirUV();
    }

    static void DesactivarUniformsUV()
    {
        Shader.SetGlobalFloat(GlobalActive, 0f);
    }
}
