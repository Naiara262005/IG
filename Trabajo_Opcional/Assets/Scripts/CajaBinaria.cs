using UnityEngine;

// Caja auxiliar cerrada con 3 interruptores binarios (101 = 5). Al abrirla libera el Núcleo Amarillo.
public class CajaBinaria : MonoBehaviour
{
    public BotonBinario[] botones = new BotonBinario[3];
    public int combinacionObjetivo = 5; // 101 en binario (4 + 1)
    public Transform tapaPivote;
    public float anguloAperturaX = -105f;
    public float velocidadApertura = 3.2f;
    public NucleoEnergia nucleoInterior;
    public GestorEscapeRoom gestor;
    public AudioSinteticoEscape audioEscape;

    public bool Abierta { get; private set; }

    Quaternion rotacionCerrada;
    Quaternion rotacionAbierta;

    void Awake()
    {
        if (tapaPivote != null)
        {
            rotacionCerrada = tapaPivote.localRotation;
            rotacionAbierta = rotacionCerrada * Quaternion.Euler(anguloAperturaX, 0f, 0f);
        }

        if (gestor == null) gestor = FindFirstObjectByType<GestorEscapeRoom>();
        if (audioEscape == null) audioEscape = FindFirstObjectByType<AudioSinteticoEscape>();

        if (nucleoInterior != null)
            nucleoInterior.Bloqueado = true;
    }

    void Update()
    {
        if (!Abierta || tapaPivote == null) return;
        tapaPivote.localRotation = Quaternion.Slerp(
            tapaPivote.localRotation,
            rotacionAbierta,
            Time.deltaTime * velocidadApertura);
    }

    public void ComprobarCombinacion()
    {
        if (Abierta || botones == null) return;

        int suma = 0;
        for (int i = 0; i < botones.Length; i++)
        {
            if (botones[i] != null && botones[i].encendido)
                suma += botones[i].valorBit;
        }

        if (suma != combinacionObjetivo) return;

        Abierta = true;
        if (nucleoInterior != null)
            nucleoInterior.Bloqueado = false;

        if (audioEscape != null) audioEscape.ReproducirAbrir();
        if (gestor != null) gestor.NotificarCajaAbierta();
    }
}
