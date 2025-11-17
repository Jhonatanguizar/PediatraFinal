using MySql.Data.MySqlClient;
using System;
using System.Windows.Forms;

namespace Pediatra
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string idUsuario = txtUsuario.Text;
            string password = txtContrasena.Text;

            if (idUsuario == "administrador" && password == "1234")
            {
                Session.IdentificacionActual = idUsuario;
                this.Hide();
                Form2 f2 = new Form2(idUsuario, "admin");
                f2.Show();
                return;
            }

            string rol = ValidarUsuario(idUsuario, password);

            if (rol != null)
            {
                // Guardar sesión y abrir Form2 pasando el id y el rol
                Session.IdentificacionActual = idUsuario;
                this.Hide();
                Form2 f2 = new Form2(idUsuario, rol);
                f2.Show();
            }
            else
            {
                MessageBox.Show("Credenciales incorrectas");
            }
        }

private string ValidarUsuario(string id, string pass)
{
    using (var conn = Conexion.ObtenerConexion())
    {
        conn.Open();

        // Ejemplo: primero buscar en doctores
        string sqlDoctor = "SELECT id FROM doctores WHERE id=@id AND password=@pass";
        MySqlCommand cmd = new MySqlCommand(sqlDoctor, conn);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.Parameters.AddWithValue("@pass", pass);
        var result = cmd.ExecuteScalar();
        if (result != null) return "doctor";

        // Buscar en pacientes
        string sqlPaciente = "SELECT id FROM pacientes WHERE id=@id AND password=@pass";
        cmd = new MySqlCommand(sqlPaciente, conn);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.Parameters.AddWithValue("@pass", pass);
        result = cmd.ExecuteScalar();
        if (result != null) return "paciente";

        // Buscar en tutores
        string sqlTutor = "SELECT id FROM tutores WHERE id=@id AND password=@pass";
        cmd = new MySqlCommand(sqlTutor, conn);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.Parameters.AddWithValue("@pass", pass);
        result = cmd.ExecuteScalar();
        if (result != null) return "tutor";
    }

    return null;
}
        private void Form1_Load(object sender, EventArgs e)
        {
        }
    }
}
