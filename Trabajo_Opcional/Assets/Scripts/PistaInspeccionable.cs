using UnityEngine;

// Permite ampliar cualquier cartel, informe o pista UV en un visor grande y legible.
public class PistaInspeccionable : MonoBehaviour, IInteractuable
{
    public string titulo = "Pista";
    public string textoPrompt = "Leer pista";
    public Texture2D imagen;
    public Color tinteImagen = Color.white;
    public bool requiereLuzUV;
    public float distanciaMaximaUV = 7.5f;

    public string ObtenerTextoInteraccion(InteraccionJugador jugador)
    {
        if (imagen == null) return string.Empty;
        if (requiereLuzUV && !EstaIluminadaPorUV(jugador))
            return string.Empty;

        return $"[Clic / E] {textoPrompt}";
    }

    public void Interactuar(InteraccionJugador jugador)
    {
        if (jugador == null || imagen == null) return;
        if (requiereLuzUV && !EstaIluminadaPorUV(jugador))
            return;

        jugador.AbrirVisorPista(titulo, imagen, tinteImagen);
    }

    bool EstaIluminadaPorUV(InteraccionJugador jugador)
    {
        if (jugador == null || jugador.EscanerEquipado == null || !jugador.EscanerEquipado.Encendido)
            return false;

        EscanerUV escaner = jugador.EscanerEquipado;
        Transform emisor = escaner.origenHaz != null
            ? escaner.origenHaz
            : (escaner.luzUV != null ? escaner.luzUV.transform : escaner.transform);

        Vector3 haciaPista = transform.position - emisor.position;
        float distancia = haciaPista.magnitude;
        float rango = Mathf.Max(distanciaMaximaUV, escaner.rango);
        if (distancia > rango || distancia < 0.001f)
            return false;

        float angulo = Vector3.Angle(emisor.forward, haciaPista);
        float mitadConoConMargen = escaner.anguloCono * 0.5f + 8f;
        return angulo <= mitadConoConMargen;
    }
}
