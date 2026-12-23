using UnityEngine;

// Vitrina que protege el Escáner UV y desliza su cristal hacia arriba al restaurar la energía.
public class VitrinaContencion : MonoBehaviour
{
    public Transform cristal;
    public float desplazamientoAltura = 1.05f;
    public float velocidadApertura = 1.8f;
    public EscanerUV escaner;

    public bool Abierta { get; private set; }

    Vector3 posicionCerrada;
    Vector3 posicionAbierta;

    void Awake()
    {
        if (cristal != null)
        {
            posicionCerrada = cristal.localPosition;
            posicionAbierta = posicionCerrada + Vector3.up * desplazamientoAltura;
        }

        if (escaner != null)
            escaner.EstablecerInteractuable(false);
    }

    void Update()
    {
        if (!Abierta || cristal == null) return;
        cristal.localPosition = Vector3.Lerp(
            cristal.localPosition,
            posicionAbierta,
            Time.deltaTime * velocidadApertura);
    }

    public void Abrir()
    {
        if (Abierta) return;
        Abierta = true;
        if (escaner != null)
            escaner.EstablecerInteractuable(true);
    }
}
