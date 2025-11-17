using MySql.Data.MySqlClient;
using System;

public class Conexion
{
    private static string cadena = "Server=localhost;Port=3306;Database=consultorio_pediatrico;Uid=root;Pwd=1234;";
    public static MySqlConnection ObtenerConexion()
    {
        return new MySqlConnection(cadena);
    }

    // Método auxiliar para probar la conexión y lanzar excepción clara si falla
    public static void ProbarConexion()
    {
        using (var conn = new MySqlConnection(cadena))
        {
            try
            {
                conn.Open();
                conn.Close();
            }
            catch (MySqlException ex)
            {
                throw new Exception("No se pudo conectar a la base de datos: " + ex.Message, ex);
            }
            catch (Exception ex)
            {
                throw new Exception("Error inesperado al conectar con la base de datos: " + ex.Message, ex);
            }
        }
    }
}
