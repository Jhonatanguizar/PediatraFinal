public static class Conexion
{
    private static string cadena = "Server=localhost;Port=3306;Database=consultorio_pediatrico;Uid=root;Pwd=1234;";

    public static MySqlConnection ObtenerConexion()
    {
        return new MySqlConnection(cadena);
    }
}