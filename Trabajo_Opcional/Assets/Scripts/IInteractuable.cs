// Contrato común para cualquier objeto interactuable mediante raycast central.
public interface IInteractuable
{
    string ObtenerTextoInteraccion(InteraccionJugador jugador);
    void Interactuar(InteraccionJugador jugador);
}
