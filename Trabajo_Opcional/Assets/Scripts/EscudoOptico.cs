using UnityEngine;

// Baja el escudo blindado del receptor láser cuando solo B y D están activos.
public class EscudoOptico : MonoBehaviour
{
    public InterruptorEscudo[] interruptores = new InterruptorEscudo[4];
    public Transform panelEscudo;
    public Collider colliderEscudo;
    public float desplazamientoBajada = 1.65f;
    public float velocidad = 2.4f;
    public GestorEscapeRoom gestor;
    public AudioSinteticoEscape audioEscape;

    public bool Abierto { get; private set; }

    Vector3 posAbierta;

    void Awake()
    {
        if (panelEscudo != null)
            posAbierta = panelEscudo.localPosition + Vector3.down * desplazamientoBajada;

        if (gestor == null) gestor = FindFirstObjectByType<GestorEscapeRoom>();
        if (audioEscape == null) audioEscape = FindFirstObjectByType<AudioSinteticoEscape>();
    }

    void Update()
    {
        if (!Abierto || panelEscudo == null) return;
        panelEscudo.localPosition = Vector3.Lerp(panelEscudo.localPosition, posAbierta, Time.deltaTime * velocidad);
    }

    public void ComprobarCombinacion()
    {
        if (Abierto || interruptores == null || interruptores.Length < 4) return;

        bool a = false, b = false, c = false, d = false;
        for (int i = 0; i < interruptores.Length; i++)
        {
            InterruptorEscudo sw = interruptores[i];
            if (sw == null) return;
            switch (sw.letra)
            {
                case "A": a = sw.encendido; break;
                case "B": b = sw.encendido; break;
                case "C": c = sw.encendido; break;
                case "D": d = sw.encendido; break;
            }
        }

        if (!(!a && b && !c && d)) return;

        Abierto = true;
        if (colliderEscudo != null) colliderEscudo.enabled = false;
        if (audioEscape != null) audioEscape.ReproducirAbrir();
        if (gestor != null) gestor.NotificarEscudoOpticoAbierto();
    }
}
