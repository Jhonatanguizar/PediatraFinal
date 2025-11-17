using MySql.Data.MySqlClient;
using System;

namespace Pediatra
{
    public static class Session
    {
        public static string IdentificacionActual { get; set; }
    }

    public class LoginServices
    {
        private readonly string connectionString;

        public LoginServices(string connStr)
        {
            connectionString = connStr;
        }

        public bool ValidarCredenciales(string identificacion, string contrasena)
        {
            using (var conn = new MySqlConnection(connectionString))
            using (var cmd = new MySqlCommand("SELECT COUNT(*) FROM usuarios WHERE identificacion = @id AND contrasena = @pwd", conn))
            {
                cmd.Parameters.AddWithValue("@id", identificacion);
                cmd.Parameters.AddWithValue("@pwd", contrasena);
                conn.Open();
                int count = Convert.ToInt32(cmd.ExecuteScalar());
                if (count > 0)
                {
                    Session.IdentificacionActual = identificacion;
                    return true;
                }
                return false;
            }
        }
    }
}
