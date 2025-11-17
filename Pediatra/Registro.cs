using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

public class Registrar
{
        public void Insertardoctor(string id, string nombre, string paterno, string materno,
                             string cedula, DateTime nacimiento, string telefono, string contrasena)
        {
            string sql = @"INSERT INTO doctores (id, nombre, paterno, materno, cedula, nacimiento, telefono)
                           VALUES (@id, @nombre, @paterno, @materno, @cedula, @nacimiento, @telefono, @contrasena)";

            using (var conn = Conexion.ObtenerConexion())
            {
                conn.Open();
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@nombre", nombre);
                cmd.Parameters.AddWithValue("@paterno", paterno);
                cmd.Parameters.AddWithValue("@materno", materno);
                cmd.Parameters.AddWithValue("@cedula", cedula);
                cmd.Parameters.AddWithValue("@nacimiento", nacimiento);
                cmd.Parameters.AddWithValue("@telefono", telefono);
                cmd.Parameters.AddWithValue("@contrasena", contrasena);
                cmd.ExecuteNonQuery();
            }
        }
    

        public void Insertarpaciente(string id, string nombre, string paterno, string materno,
                             DateTime nacimiento, string genero, string idTutor,
                             string telefono, string historial, string alergias,
                             string enfermedades, string antecedentes, string contrasena)
        {
            string sql = @"INSERT INTO pacientes (id, nombre, paterno, materno, nacimiento, genero, idTutor,
                                                  telefono, historial, alergias, enfermedades, antecedentes, estatus, contrasena)
                           VALUES (@id, @nombre, @paterno, @materno, @nacimiento, @genero, @idTutor,
                                   @telefono, @historial, @alergias, @enfermedades, @antecedentes, 'P', @contrasena)";

            using (var conn = Conexion.ObtenerConexion())
            {
                conn.Open();
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@nombre", nombre);
                cmd.Parameters.AddWithValue("@paterno", paterno);
                cmd.Parameters.AddWithValue("@materno", materno);
                cmd.Parameters.AddWithValue("@nacimiento", nacimiento);
                cmd.Parameters.AddWithValue("@genero", genero);
                cmd.Parameters.AddWithValue("@idTutor", idTutor);
                cmd.Parameters.AddWithValue("@telefono", telefono);
                cmd.Parameters.AddWithValue("@historial", historial);
                cmd.Parameters.AddWithValue("@alergias", alergias);
                cmd.Parameters.AddWithValue("@enfermedades", enfermedades);
                cmd.Parameters.AddWithValue("@antecedentes", antecedentes);
                cmd.Parameters.AddWithValue("@contrasena", contrasena);
            cmd.ExecuteNonQuery();
            }
        }


        public void Insertartutor(string id, string nombre, string paterno, string materno,
                             DateTime nacimiento, string genero)
        {
            string sql = @"INSERT INTO tutores (id, nombre, paterno, materno, nacimiento, genero)
                           VALUES (@id, @nombre, @paterno, @materno, @nacimiento, @genero)";

            using (var conn = Conexion.ObtenerConexion())
            {
                conn.Open();
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@nombre", nombre);
                cmd.Parameters.AddWithValue("@paterno", paterno);
                cmd.Parameters.AddWithValue("@materno", materno);
                cmd.Parameters.AddWithValue("@nacimiento", nacimiento);
                cmd.Parameters.AddWithValue("@genero", genero);
            cmd.ExecuteNonQuery();
            }
        }

        public void Insertarcita(string id, string fecha, string hora, int idPaciente, int idTutor,
                             string vacuna, string estatus = "P")
        {
            List<string> vacunasPermitidas = new List<string> {
                "Tuberculosis","Hepatitis B","Pentacalente acelular DPaR + VPI Hib","Rotavirus","Neumococica conjugada"
            };
            List<string> estatusPermitidos = new List<string> { "A", "R", "C", "P" };

            if (!vacunasPermitidas.Contains(vacuna))
                throw new ArgumentException("Vacuna no permitida");
            if (!estatusPermitidos.Contains(estatus))
                throw new ArgumentException("Estatus no permitido");

            string sql = @"INSERT INTO citas (id, fecha, hora, idPaciente, idTutor, vacuna, estatus)
                           VALUES (@id, @fecha, @hora, @idPaciente, @idTutor, @vacuna, @estatus)";

            using (var conn = Conexion.ObtenerConexion())
            {
                conn.Open();
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@fecha", fecha);
                cmd.Parameters.AddWithValue("@hora", hora);
                cmd.Parameters.AddWithValue("@idPaciente", idPaciente);
                cmd.Parameters.AddWithValue("@idTutor", idTutor);
                cmd.Parameters.AddWithValue("@vacuna", vacuna);
                cmd.Parameters.AddWithValue("@estatus", estatus);
                cmd.ExecuteNonQuery();
            }
        }
    }