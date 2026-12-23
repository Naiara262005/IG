// Estado ligero que persiste entre las escenas del complejo Sector 05.
public static class EstadoProgreso
{
    public static float TiempoSala1;
    public static float TiempoSala2;
    public static float TiempoSala3;
    public static bool EscanerUVAdquirido;

    public static void Reiniciar()
    {
        TiempoSala1 = 0f;
        TiempoSala2 = 0f;
        TiempoSala3 = 0f;
        EscanerUVAdquirido = false;
    }
}
