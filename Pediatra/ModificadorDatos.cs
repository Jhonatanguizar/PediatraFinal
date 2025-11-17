using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace Pediatra
{
    internal class ModificadorDatos
    {
        // Métodos existentes (conservados)
        public bool ModificarPediatra(string id, string nombre, string materno, string paterno, string cedula, string telefono)
        {
            using (var conn = Conexion.ObtenerConexion())
            using (var cmd = new MySqlCommand(@"UPDATE Pediatras SET 
        nombre = @nombre, materno = @materno, paterno = @paterno,
        cedula = @cedula, telefono = @telefono,
        WHERE id_pediatra = @id", conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@nombre", nombre);
                cmd.Parameters.AddWithValue("@materno", materno);
                cmd.Parameters.AddWithValue("@paterno", paterno);
                cmd.Parameters.AddWithValue("@cedula", cedula);
                cmd.Parameters.AddWithValue("@telefono", telefono);


                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool ModificarTutor(string id, string nombre, string materno, string paterno,
                           string telefono)
        {
            using (var conn = Conexion.ObtenerConexion())
            using (var cmd = new MySqlCommand(@"UPDATE Tutores SET 
        nombre = @nombre, materno = @materno, 
        paterno = @paterno,
        telefono = @telefono
        WHERE id_tutor = @id", conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@nombre", nombre);
                cmd.Parameters.AddWithValue("@materno", materno);
                cmd.Parameters.AddWithValue("@paterno", paterno);
                cmd.Parameters.AddWithValue("@telefono", telefono);


                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool ModificarPaciente(string id, string nombre, string materno, string paterno)
        {
            using (var conn = Conexion.ObtenerConexion())
            using (var cmd = new MySqlCommand(@"UPDATE Pacientes SET 
        nombre = @nombre, 
        materno = @materno, 
        paterno = @paterno,
        edad = @edad, 
        WHERE id_paciente = @id", conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@nombre", nombre);
                cmd.Parameters.AddWithValue("@materno", materno);
                cmd.Parameters.AddWithValue("@paterno", paterno);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // NUEVOS MÉTODOS: Actualizan solo los campos presentes en el diccionario.
        // campos: clave = nombre de columna en la BD, valor = valor a setear.
        public bool ModificarPediatraCampos(string id, Dictionary<string, object> campos)
        {
            return EjecutarUpdateDinamico("Pediatras", "id_pediatra", id, campos, new HashSet<string>
            {
                "nombre","materno","paterno","cedula","telefono"
            });
        }

        public bool ModificarTutorCampos(string id, Dictionary<string, object> campos)
        {
            return EjecutarUpdateDinamico("Tutores", "id_tutor", id, campos, new HashSet<string>
            {
                "nombre","materno","paterno","telefono"
            });
        }

        public bool ModificarPacienteCampos(string id, Dictionary<string, object> campos)
        {
            return EjecutarUpdateDinamico("Pacientes", "id_paciente", id, campos, new HashSet<string>
            {
                "nombre","materno","paterno"
            });
        }

        // Helper genérico
        private bool EjecutarUpdateDinamico(string tabla, string pkColumn, string id, Dictionary<string, object> campos, HashSet<string> columnasPermitidas)
        {
            if (string.IsNullOrWhiteSpace(id)) throw new ArgumentException("id vacío", nameof(id));
            if (campos == null || campos.Count == 0) return false;

            var partes = new List<string>();
            using (var conn = Conexion.ObtenerConexion())
            using (var cmd = new MySqlCommand())
            {
                cmd.Connection = conn;

                foreach (var kv in campos)
                {
                    var col = kv.Key;
                    if (!columnasPermitidas.Contains(col)) continue; // ignorar columnas no permitidas
                    var paramName = "@p_" + col;
                    partes.Add("`" + col + "` = " + paramName);
                    cmd.Parameters.AddWithValue(paramName, kv.Value ?? DBNull.Value);
                }

                if (partes.Count == 0) return false; // no hay columnas válidas que actualizar

                var sql = $"UPDATE `{tabla}` SET {string.Join(", ", partes)} WHERE `{pkColumn}` = @pk LIMIT 1;";
                cmd.CommandText = sql;
                cmd.Parameters.AddWithValue("@pk", id);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
