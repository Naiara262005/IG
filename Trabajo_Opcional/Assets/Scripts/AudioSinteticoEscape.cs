using UnityEngine;

// Genera y reproduce audio sci-fi procedural si no se asignan clips externos en el Inspector.
public class AudioSinteticoEscape : MonoBehaviour
{
    [Header("Volúmenes")]
    [Range(0f, 1f)] public float volumenAmbiente = 0.14f;
    [Range(0f, 1f)] public float volumenSfx = 0.55f;

    [Header("Clips opcionales (si están vacíos se sintetizan)")]
    public AudioClip clipAmbiente;
    public AudioClip clipClick;
    public AudioClip clipAbrir;
    public AudioClip clipEncajar;
    public AudioClip clipUV;
    public AudioClip clipTecla;
    public AudioClip clipError;
    public AudioClip clipVictoria;

    AudioSource fuenteAmbiente;
    AudioSource fuenteSfx;
    const int Frecuencia = 44100;

    void Awake()
    {
        fuenteAmbiente = gameObject.AddComponent<AudioSource>();
        fuenteAmbiente.loop = true;
        fuenteAmbiente.playOnAwake = false;
        fuenteAmbiente.spatialBlend = 0f;
        fuenteAmbiente.volume = volumenAmbiente;

        fuenteSfx = gameObject.AddComponent<AudioSource>();
        fuenteSfx.loop = false;
        fuenteSfx.playOnAwake = false;
        fuenteSfx.spatialBlend = 0f;
        fuenteSfx.volume = volumenSfx;

        if (clipAmbiente == null) clipAmbiente = CrearAmbiente(4f);
        if (clipClick == null) clipClick = CrearTono("Click", 720f, 520f, 0.08f, 0.55f, false);
        if (clipAbrir == null) clipAbrir = CrearDeslizarHidraulico("Abrir", 0.75f);
        if (clipEncajar == null) clipEncajar = CrearEncaje("Encajar", 0.42f);
        if (clipUV == null) clipUV = CrearTono("UV", 980f, 1320f, 0.09f, 0.45f, false);
        if (clipTecla == null) clipTecla = CrearTono("Tecla", 1040f, 1040f, 0.06f, 0.40f, false);
        if (clipError == null) clipError = CrearError("Error", 0.38f);
        if (clipVictoria == null) clipVictoria = CrearVictoria("Victoria", 1.4f);

        fuenteAmbiente.clip = clipAmbiente;
        fuenteAmbiente.Play();
    }

    public void ReproducirClick() => Reproducir(clipClick, 0.85f);
    public void ReproducirAbrir() => Reproducir(clipAbrir, 1f);
    public void ReproducirEncajar() => Reproducir(clipEncajar, 1f);
    public void ReproducirUV() => Reproducir(clipUV, 0.75f);
    public void ReproducirTecla() => Reproducir(clipTecla, 0.7f);
    public void ReproducirError() => Reproducir(clipError, 0.9f);
    public void ReproducirVictoria() => Reproducir(clipVictoria, 1f);

    void Reproducir(AudioClip clip, float escala)
    {
        if (clip == null || fuenteSfx == null) return;
        fuenteSfx.PlayOneShot(clip, volumenSfx * escala);
    }

    static AudioClip CrearAmbiente(float duracion)
    {
        int n = Mathf.RoundToInt(Frecuencia * duracion);
        float[] datos = new float[n];
        for (int i = 0; i < n; i++)
        {
            float t = (float)i / Frecuencia;
            float baseHum = Mathf.Sin(2f * Mathf.PI * 55f * t) * 0.45f;
            float harmonico = Mathf.Sin(2f * Mathf.PI * 110f * t) * 0.18f;
            float modulacion = 0.7f + 0.3f * Mathf.Sin(2f * Mathf.PI * 0.5f * t);
            datos[i] = (baseHum + harmonico) * modulacion * 0.45f;
        }
        return CrearClip("AmbienteLab", datos);
    }

    static AudioClip CrearTono(string nombre, float fInicio, float fFin, float duracion, float amp, bool cuadrada)
    {
        int n = Mathf.RoundToInt(Frecuencia * duracion);
        float[] datos = new float[n];
        float fase = 0f;
        for (int i = 0; i < n; i++)
        {
            float u = (float)i / n;
            float freq = Mathf.Lerp(fInicio, fFin, u);
            fase += 2f * Mathf.PI * freq / Frecuencia;
            float onda = cuadrada ? Mathf.Sign(Mathf.Sin(fase)) : Mathf.Sin(fase);
            float env = Mathf.Sin(Mathf.PI * u) * (1f - 0.5f * u);
            datos[i] = onda * env * amp;
        }
        return CrearClip(nombre, datos);
    }

    static AudioClip CrearDeslizarHidraulico(string nombre, float duracion)
    {
        int n = Mathf.RoundToInt(Frecuencia * duracion);
        float[] datos = new float[n];
        var rng = new System.Random(101);
        float filtro = 0f;
        for (int i = 0; i < n; i++)
        {
            float u = (float)i / n;
            float ruido = (float)(rng.NextDouble() * 2.0 - 1.0);
            filtro = Mathf.Lerp(filtro, ruido, 0.14f);
            float servo = Mathf.Sin(2f * Mathf.PI * Mathf.Lerp(120f, 240f, u) * i / Frecuencia) * 0.15f;
            float env = Mathf.Sin(Mathf.PI * u);
            datos[i] = Mathf.Clamp((filtro * 0.65f + servo) * env * 0.7f, -1f, 1f);
        }
        return CrearClip(nombre, datos);
    }

    static AudioClip CrearEncaje(string nombre, float duracion)
    {
        int n = Mathf.RoundToInt(Frecuencia * duracion);
        float[] datos = new float[n];
        float fase = 0f;
        for (int i = 0; i < n; i++)
        {
            float u = (float)i / n;
            float freq = Mathf.Lerp(260f, 780f, Mathf.Pow(u, 0.55f));
            fase += 2f * Mathf.PI * freq / Frecuencia;
            float golpe = Mathf.Sin(fase) * 0.65f + Mathf.Sin(fase * 2f) * 0.25f;
            float env = Mathf.Clamp01(u * 20f) * Mathf.Exp(-4.2f * u);
            datos[i] = golpe * env * 0.7f;
        }
        return CrearClip(nombre, datos);
    }

    static AudioClip CrearError(string nombre, float duracion)
    {
        int n = Mathf.RoundToInt(Frecuencia * duracion);
        float[] datos = new float[n];
        for (int i = 0; i < n; i++)
        {
            float u = (float)i / n;
            float t = (float)i / Frecuencia;
            float pitido = (u < 0.45f || u > 0.55f) ? 1f : 0f;
            float onda = Mathf.Sign(Mathf.Sin(2f * Mathf.PI * 185f * t)) * 0.55f +
                         Mathf.Sin(2f * Mathf.PI * 140f * t) * 0.35f;
            float env = Mathf.Clamp01(Mathf.Min(u * 25f, (1f - u) * 18f));
            datos[i] = onda * pitido * env * 0.45f;
        }
        return CrearClip(nombre, datos);
    }

    static AudioClip CrearVictoria(string nombre, float duracion)
    {
        float[] notas = { 523.25f, 659.25f, 783.99f, 1046.5f }; // Do5 Mi5 Sol5 Do6
        int n = Mathf.RoundToInt(Frecuencia * duracion);
        float[] datos = new float[n];
        for (int i = 0; i < n; i++)
        {
            float t = (float)i / Frecuencia;
            float u = (float)i / n;
            float suma = 0f;
            for (int k = 0; k < notas.Length; k++)
            {
                float inicio = k * 0.14f;
                if (t < inicio) continue;
                float lt = t - inicio;
                float env = Mathf.Clamp01(lt * 30f) * Mathf.Exp(-2.2f * lt);
                suma += Mathf.Sin(2f * Mathf.PI * notas[k] * lt) * env;
            }
            float fadeOut = Mathf.Clamp01((1f - u) * 6f);
            datos[i] = Mathf.Clamp(suma * 0.28f * fadeOut, -1f, 1f);
        }
        return CrearClip(nombre, datos);
    }

    static AudioClip CrearClip(string nombre, float[] datos)
    {
        AudioClip clip = AudioClip.Create(nombre, datos.Length, 1, Frecuencia, false);
        clip.SetData(datos, 0);
        return clip;
    }
}
