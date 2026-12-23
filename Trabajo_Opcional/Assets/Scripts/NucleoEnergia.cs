using UnityEngine;

public enum ColorNucleo
{
    Cian,
    Magenta,
    Amarillo
}

// Núcleo de energía coleccionable que el jugador puede coger y colocar en un pedestal.
public class NucleoEnergia : MonoBehaviour, IInteractuable
{
    public ColorNucleo colorNucleo;
    public string nombreVisible = "Núcleo";
    public bool Bloqueado { get; set; }

    public PedestalEnergia PedestalActual { get; set; }

    Collider[] colliders;

    void Awake()
    {
        colliders = GetComponentsInChildren<Collider>(true);
    }

    public string ObtenerTextoInteraccion(InteraccionJugador jugador)
    {
        if (Bloqueado || jugador == null || jugador.NucleoEnMano != null)
            return string.Empty;

        return $"[Clic / E] Coger {nombreVisible}";
    }

    public void Interactuar(InteraccionJugador jugador)
    {
        if (Bloqueado || jugador == null || jugador.NucleoEnMano != null)
            return;

        if (PedestalActual != null)
        {
            PedestalActual.LiberarNucleo();
            PedestalActual = null;
        }

        jugador.CogerNucleo(this);
    }

    public void TomarEnMano(Transform anclaje)
    {
        EstablecerCollidersActivos(false);
        transform.SetParent(anclaje, false);
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;
    }

    public void ColocarEnPedestal(Transform puntoEncaje, PedestalEnergia pedestal)
    {
        PedestalActual = pedestal;
        transform.SetParent(puntoEncaje, false);
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;
        EstablecerCollidersActivos(false);
    }

    public void SoltarEnMundo(Vector3 posicion, Quaternion rotacion)
    {
        PedestalActual = null;
        transform.SetParent(null, true);
        transform.position = posicion;
        transform.rotation = rotacion;
        EstablecerCollidersActivos(true);
    }

    void EstablecerCollidersActivos(bool activos)
    {
        if (colliders == null)
            colliders = GetComponentsInChildren<Collider>(true);

        for (int i = 0; i < colliders.Length; i++)
        {
            if (colliders[i] != null)
                colliders[i].enabled = activos;
        }
    }
}
