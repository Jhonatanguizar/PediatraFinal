using MySql.Data.MySqlClient;
using System;
using System.Data;

public class Consultar
{
    public DataTable Buscarpaciente(string variable)
    {
        string sql = @"SELECT p.id, 
                                  CONCAT(p.nombre,' ',p.paterno,' ',p.materno) AS paciente,
                                  CONCAT(t.nombre,' ',t.paterno,' ',t.materno) AS tutor,
                                  p.nacimiento, p.genero, p.telefono, p.historial, 
                                  p.alergias, p.estatus, p.enfermedades, p.antecedentes
                           FROM pacientes p
                           INNER JOIN tutores t ON p.idTutor = t.id
                           WHERE CONCAT(p.nombre,' ',p.paterno,' ',p.materno) LIKE @var";

        using (var conn = Conexion.ObtenerConexion())
        {
            conn.Open();
            MySqlCommand cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@var", "%" + (variable ?? "") + "%");
            MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            return dt;
        }
    }

    // Nuevo: obtener paciente por id
    public DataRow BuscarPacientePorId(string id)
    {
        string sql = @"SELECT p.id, p.nombre, p.paterno, p.materno,
                              CONCAT(p.nombre,' ',p.paterno,' ',p.materno) AS nombreCompleto,
                              p.nacimiento, p.genero, p.telefono, p.historial, p.alergias, p.estatus
                       FROM pacientes p
                       WHERE p.id = @id";

        using (var conn = Conexion.ObtenerConexion())
        {
            conn.Open();
            MySqlCommand cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);
            MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            if (dt.Rows.Count > 0) return dt.Rows[0];
            return null;
        }
    }

    // Nuevo: obtener doctor por id
    public DataRow BuscarDoctorPorId(string id)
    {
        string sql = @"SELECT id, nombre, paterno, materno, CONCAT(nombre,' ',paterno,' ',materno) AS nombreCompleto,
                              cedula, nacimiento, telefono
                       FROM doctores
                       WHERE id = @id";

        using (var conn = Conexion.ObtenerConexion())
        {
            conn.Open();
            MySqlCommand cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);
            MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            if (dt.Rows.Count > 0) return dt.Rows[0];
            return null;
        }
    }

    public DataTable Buscartutor(string variable)
    {
        string sql = @"SELECT id, CONCAT(nombre,' ',paterno,' ',materno) AS tutor,
                                 Nacimiento, genero
                           FROM tutores
                           WHERE CONCAT(nombre,' ',paterno,' ',materno) LIKE @var";

        using (var conn = Conexion.ObtenerConexion())
        {
            conn.Open();
            MySqlCommand cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@var", "%" + (variable ?? "") + "%");
            MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            return dt;
        }
    }

    public DataTable Buscardoctor(string variable)
    {
        string sql = @"SELECT id, CONCAT(nombre,' ',paterno,' ',materno) AS doctor,
                                  cedula, nacimiento, telefono
                           FROM doctores
                           WHERE CONCAT(nombre,' ',paterno,' ',materno) LIKE @var";

        using (var conn = Conexion.ObtenerConexion())
        {
            conn.Open();
            MySqlCommand cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@var", "%" + (variable ?? "") + "%");
            MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            return dt;
        }
    }

    public DataTable Buscarcita(string variable)
    {
        // Ejemplo simple para devolver citas; ajusta la consulta según tu esquema real
        string sql = @"SELECT id, fecha, hora, idPaciente, idTutor, vacuna, estatus
                       FROM citas
                       WHERE id LIKE @var OR vacuna LIKE @var";

        using (var conn = Conexion.ObtenerConexion())
        {
            conn.Open();
            MySqlCommand cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@var", "%" + (variable ?? "") + "%");
            MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            return dt;
        }
    }

    // Nuevo: buscar citas filtrando por identificacion (idPaciente, idTutor o idPediatra)
    public DataTable BuscarCitasPorIdentificacion(string identificacion)
    {
        string sql = @"SELECT id, fecha, hora, idPaciente, idTutor, idPediatra, vacuna, estatus
                       FROM citas
                       WHERE idPaciente = @id OR idTutor = @id OR idPediatra = @id";

        using (var conn = Conexion.ObtenerConexion())
        {
            conn.Open();
            MySqlCommand cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", identificacion);
            MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            return dt;
        }
    }

    // Nuevo: obtener citas por estatus
    public DataTable ObtenerCitasPorEstatus(string estatus)
    {
        string sql = @"SELECT id, fecha, hora, idPaciente, idTutor, idPediatra, vacuna, estatus
                       FROM citas
                       WHERE estatus = @estatus";

        using (var conn = Conexion.ObtenerConexion())
        {
            conn.Open();
            MySqlCommand cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@estatus", estatus);
            MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            return dt;
        }
    }

    // Nuevo: obtener todas las citas
    public DataTable ObtenerTodasLasCitas()
    {
        string sql = @"SELECT id, fecha, hora, idPaciente, idTutor, idPediatra, vacuna, estatus
                       FROM citas";

        using (var conn = Conexion.ObtenerConexion())
        {
            conn.Open();
            MySqlCommand cmd = new MySqlCommand(sql, conn);
            MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            return dt;
        }
    }

    // Nuevo: actualizar estatus de una cita (rechazar o cambiar estatus)
    public bool ActualizarEstatusCita(string idCita, string estatus)
    {
        string sql = "UPDATE citas SET estatus = @estatus WHERE id = @id";
        using (var conn = Conexion.ObtenerConexion())
        {
            conn.Open();
            MySqlCommand cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@estatus", estatus);
            cmd.Parameters.AddWithValue("@id", idCita);
            int rows = cmd.ExecuteNonQuery();
            return rows > 0;
        }
    }

    // Nuevo: aceptar cita y asignar idPediatra
    public bool AceptarCita(string idCita, string idPediatra)
    {
        string sql = "UPDATE citas SET estatus = 'A', idPediatra = @idPediatra WHERE id = @id";
        using (var conn = Conexion.ObtenerConexion())
        {
            conn.Open();
            MySqlCommand cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@idPediatra", idPediatra);
            cmd.Parameters.AddWithValue("@id", idCita);
            int rows = cmd.ExecuteNonQuery();
            return rows > 0;
        }
    }
}
