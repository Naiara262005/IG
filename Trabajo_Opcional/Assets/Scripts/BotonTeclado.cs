using UnityEngine;

// Botón físico 3D del teclado de salida ("0"-"9", "C" o "OK").
public class BotonTeclado : MonoBehaviour, IInteractuable
{
    public string valor = "0";
    public TecladoSalida teclado;
    public float desplazamientoPulsacion = 0.014f;

    Vector3 posicionBase;
    float temporizadorPulsacion;

    void Awake()
    {
        posicionBase = transform.localPosition;
    }

    void Update()
    {
        if (temporizadorPulsacion > 0f)
        {
            temporizadorPulsacion -= Time.deltaTime;
            float offset = temporizadorPulsacion > 0f ? desplazamientoPulsacion : 0f;
            transform.localPosition = posicionBase + Vector3.forward * offset;
        }
    }

    public string ObtenerTextoInteraccion(InteraccionJugador jugador)
    {
        if (teclado == null || teclado.Desbloqueado) return string.Empty;
        if (!teclado.ConEnergia) return "Teclado sin energía";

        if (valor == "C") return "[Clic / E] Borrar código";
        if (valor == "OK") return "[Clic / E] Confirmar código";
        return $"[Clic / E] Pulsar {valor}";
    }

    public void Interactuar(InteraccionJugador jugador)
    {
        if (teclado == null || !teclado.ConEnergia || teclado.Desbloqueado) return;

        temporizadorPulsacion = 0.12f;
        teclado.PulsarTecla(valor);
    }
}
