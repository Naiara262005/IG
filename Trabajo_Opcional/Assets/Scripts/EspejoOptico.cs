using UnityEngine;

// Espejo óptico giratorio (pasos de 45°) o dañado (bloqueado apuntando al interruptor B).
public class EspejoOptico : MonoBehaviour, IInteractuable
{
    public bool danado;
    public float anguloInicialY;
    public float velocidadGiro = 8f;

    float anguloObjetivoY;

    void Awake()
    {
        anguloObjetivoY = anguloInicialY;
        transform.localRotation = Quaternion.Euler(0f, anguloObjetivoY, 0f);
    }

    void Update()
    {
        Quaternion objetivo = Quaternion.Euler(0f, anguloObjetivoY, 0f);
        transform.localRotation = Quaternion.Slerp(transform.localRotation, objetivo, Time.deltaTime * velocidadGiro);
    }

    public string ObtenerTextoInteraccion(InteraccionJugador jugador)
    {
        if (danado) return "Espejo dañado (atascado)";
        return "[Clic / E] Girar espejo 45°";
    }

    public void Interactuar(InteraccionJugador jugador)
    {
        if (danado) return;
        anguloObjetivoY = (anguloObjetivoY + 45f) % 360f;
        if (jugador != null && jugador.audioEscape != null)
            jugador.audioEscape.ReproducirClick();
    }
}
