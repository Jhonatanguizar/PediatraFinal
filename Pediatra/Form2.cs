using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Pediatra
{
    public partial class Form2 : Form
    {
        private Consultar consultar = new Consultar();
        private ModificadorDatos modificador = new ModificadorDatos();
        private string usuarioActual;
        private string rolActual;

        public Form2()
        {
            InitializeComponent();
            ConectarEventos();
        }

        public Form2(string usuarioActual, string rol)
        {
            InitializeComponent();
            this.usuarioActual = usuarioActual;
            this.rolActual = rol;
            ConectarEventos();
            InicializarSegunRol();
            CargarInfoUsuario();
        }

        private void ConectarEventos()
        {
            btVerCitasRechazadas.Click += BtVerCitasRechazadas_Click;
            btCitaSinConfirmar.Click += BtCitaSinConfirmar_Click;
            btVerTodasLasCitas.Click += BtVerTodasLasCitas_Click;
            btCancelarCita.Click += BtCancelarCita_Click;
            btAceptarCita.Click += BtAceptarCita_Click;

            // Conectar los botones de guardar en las pestañas de agregar
            GuardarPaciente.Click += GuardarPaciente_Click;
            GuardarTutor.Click += GuardarTutor_Click;
            GuardarDoctor.Click += GuardarDoctor_Click;

            // Botón de modificar datos
            btModificar.Click += BtModificarDatos_Click;
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            // No usar aquí para inicialización principal cuando se usa el constructor con parámetros
        }

        private void InicializarSegunRol()
        {
            // Limpiar todas las pestañas y luego agregar solo las necesarias
            tabControl1.TabPages.Clear();

            // Pestañas para administración
            tabControl1.TabPages.Add(tbAgregarPaciente);
            tabControl1.TabPages.Add(tbAgregarTutor);
            tabControl1.TabPages.Add(tbAgregarDoctor);
            tabControl1.TabPages.Add(tbModificar);
            tabControl1.TabPages.Add(tbModificarC);

            // Pestañas solo para paciente o doctor
            if (rolActual == "paciente" || rolActual == "doctor")
            {
                tabControl1.TabPages.Add(tbVerCitas);
                tabControl1.TabPages.Add(tbCrearCita);
            }

            // administración solo para admin o doctor
            if (rolActual == "admin" || rolActual == "doctor")
            {
                tabControl1.TabPages.Add(tbAdministrarCitas);
                tabControl1.TabPages.Add(tbCrearCita);
                tabControl1.TabPages.Add(tbAgregarPaciente);
                tabControl1.TabPages.Add(tbAgregarTutor);
            }
        }

        private void CargarInfoUsuario()
        {
            try
            {
                if (string.IsNullOrEmpty(usuarioActual))
                {
                    MessageBox.Show("No se proporcionó identificación de usuario.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Dependiendo del rol, obtener datos y mostrarlos en los labels
                if (rolActual == "paciente")
                {
                    DataRow paciente = consultar.BuscarPacientePorId(usuarioActual);
                    if (paciente != null)
                    {
                        string nombre = paciente.Table.Columns.Contains("nombre") ? (paciente["nombre"]?.ToString() ?? "") : "";
                        string paterno = paciente.Table.Columns.Contains("paterno") ? (paciente["paterno"]?.ToString() ?? "") : "";
                        string materno = paciente.Table.Columns.Contains("materno") ? (paciente["materno"]?.ToString() ?? "") : "";

                        lbNombrePaciente.Text = string.Join(" ", new[] { nombre, paterno, materno }.Where(s => !string.IsNullOrWhiteSpace(s))).Trim();
                        lbApellidoPaterno.Text = string.Join(" ", new[] { paterno, materno }.Where(s => !string.IsNullOrWhiteSpace(s))).Trim();

                    }
                }
                else if (rolActual == "doctor" || rolActual == "admin")
                {
                    DataRow doctor = consultar.BuscarDoctorPorId(usuarioActual);
                    if (doctor != null)
                    {
                        string nombre = doctor.Table.Columns.Contains("nombre") ? (doctor["nombre"]?.ToString() ?? "") : "";
                        string paterno = doctor.Table.Columns.Contains("paterno") ? (doctor["paterno"]?.ToString() ?? "") : "";
                        string materno = doctor.Table.Columns.Contains("materno") ? (doctor["materno"]?.ToString() ?? "") : "";

                        // Usar los mismos labels para mostrar nombre y apellidos concatenados
                        lbNombrePaciente.Text = string.Join(" ", new[] { nombre, paterno, materno }.Where(s => !string.IsNullOrWhiteSpace(s))).Trim();
                        lbApellidoPaterno.Text = string.Join(" ", new[] { paterno, materno }.Where(s => !string.IsNullOrWhiteSpace(s))).Trim();
                    }
                }

                // Cargar citas filtradas por identificación (incluye idPaciente, idTutor o idPediatra)
                DataTable citas = consultar.BuscarCitasPorIdentificacion(usuarioActual);
                dgvUsuarioCitas.DataSource = citas;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar información: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtVerCitasRechazadas_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = consultar.ObtenerCitasPorEstatus("R");
                dgvCitas.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al obtener citas rechazadas: " + ex.Message);
            }
        }

        private void BtCitaSinConfirmar_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = consultar.ObtenerCitasPorEstatus("P");
                dgvCitas.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al obtener citas sin confirmar: " + ex.Message);
            }
        }

        private void BtVerTodasLasCitas_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = consultar.ObtenerTodasLasCitas();
                dgvCitas.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al obtener todas las citas: " + ex.Message);
            }
        }

        private void BtCancelarCita_Click(object sender, EventArgs e)
        {
            try
            {
                string idCita = tbIdCita.Text;
                if (string.IsNullOrWhiteSpace(idCita))
                {
                    MessageBox.Show("Ingrese el ID de la cita a cancelar.");
                    return;
                }

                bool ok = consultar.ActualizarEstatusCita(idCita, "R");
                if (ok)
                {
                    MessageBox.Show("Cita rechazada correctamente.");
                    // refrescar tabla
                    DataTable dt = consultar.ObtenerCitasPorEstatus("P");
                    dgvCitas.DataSource = dt;
                }
                else
                {
                    MessageBox.Show("No se pudo actualizar la cita.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cancelar cita: " + ex.Message);
            }
        }

        private void BtAceptarCita_Click(object sender, EventArgs e)
        {
            try
            {
                string idCita = tbIdCita.Text;
                string idPediatra = tbIdpediatra.Text;
                if (string.IsNullOrWhiteSpace(idCita) || string.IsNullOrWhiteSpace(idPediatra))
                {
                    MessageBox.Show("Ingrese ID de cita y ID del pediatra para aceptar.");
                    return;
                }

                bool ok = consultar.AceptarCita(idCita, idPediatra);
                if (ok)
                {
                    MessageBox.Show("Cita aceptada y asignada al pediatra.");
                    DataTable dt = consultar.ObtenerCitasPorEstatus("P");
                    dgvCitas.DataSource = dt;
                }
                else
                {
                    MessageBox.Show("No se pudo aceptar la cita.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al aceptar cita: " + ex.Message);
            }
        }

        // Guardar Paciente: lee campos de la pestaña y llama a Registrar.Paciente.Insertar
        private void GuardarPaciente_Click(object sender, EventArgs e)
        {
            try
            {
                string id = txtId.Text;
                string nombre = txtNombre.Text;
                string paterno = txtPaterno.Text;
                string materno = txtMaterno.Text;
                DateTime nacimiento = DateTime.MinValue;
                DateTime.TryParse(dtpNacimiento.Text, out nacimiento);
                string genero = comboGenero.Text;
                string idTutor = txtIdTutor.Text;
                string telefono = txtTelefono.Text;
                string historial = txtHistorial.Text;
                string alergias = txtAlergias.Text;
                string enfermedades = txtEnfermedades.Text;
                string antecedentes = txtAntecedentes.Text;
                string contrasena = tbPcontrasena.Text;

                var registrar = new Registrar();
                registrar.Insertarpaciente(id, nombre, paterno, materno, nacimiento, genero, idTutor, telefono, historial, alergias, enfermedades, antecedentes, contrasena);

                MessageBox.Show("Paciente guardado correctamente.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar paciente: " + ex.Message);
            }
        }

        // Guardar Tutor: lee campos y llama a Registrar.Tutor.Insertar
        private void GuardarTutor_Click(object sender, EventArgs e)
        {
            try
            {
                string id = tbpCurp.Text;
                string nombre = tbpNombre.Text;
                string paterno = tbpPaterno.Text;
                string materno = tbpMaterno.Text;
                DateTime nacimiento = DateTime.MinValue;
                DateTime.TryParse(tbpFecNac.Text, out nacimiento);
                string genero = tbpGenero.Text;


                var registrar = new Registrar();
                registrar.Insertartutor(id, nombre, paterno, materno, nacimiento, genero);

                MessageBox.Show("Tutor guardado correctamente.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar tutor: " + ex.Message);
            }
        }

        // Guardar Doctor: lee campos y llama a Registrar.Doctor.Insertar
        private void GuardarDoctor_Click(object sender, EventArgs e)
        {
            try
            {
                string id = tbdCurp.Text;
                string nombre = tbdNombre.Text;
                string paterno = tbdPaterno.Text;
                string materno = tbdMaterno.Text;
                string cedula = tbCedula.Text;
                DateTime nacimiento = DateTime.MinValue;
                DateTime.TryParse(tbdFecNac.Text, out nacimiento);
                string telefono = tbdTelefono.Text;
                string contrasena = tbDContrasena.Text;

                var registrar = new Registrar();
                registrar.Insertardoctor(id, nombre, paterno, materno, cedula, nacimiento, telefono, contrasena);

                MessageBox.Show("Doctor guardado correctamente.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar doctor: " + ex.Message);
            }
        }

        // Manejador para el botón de modificar datos
        private void BtModificarDatos_Click(object sender, EventArgs e)
        {
            try
            {
                string id = tbIdModificar.Text?.Trim(); // control que contiene el id a modificar
                if (string.IsNullOrWhiteSpace(id))
                {
                    MessageBox.Show("Ingrese el ID del registro a modificar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Construir diccionario con los campos no vacíos. Los nombres de clave deben coincidir con las columnas de la BD.
                var campos = new Dictionary<string, object>();

                // Controles de ejemplo: ajusta nombres si tu Designer usa otros
                if (!string.IsNullOrWhiteSpace(tbNModificar.Text)) campos["nombre"] = tbNModificar.Text.Trim();
                if (!string.IsNullOrWhiteSpace(tbPModificar.Text)) campos["paterno"] = tbPModificar.Text.Trim();
                if (!string.IsNullOrWhiteSpace(tbMModificar.Text)) campos["materno"] = tbMModificar.Text.Trim();
                if (!string.IsNullOrWhiteSpace(tbCModificar.Text)) campos["cedula_profesional"] = tbCModificar.Text.Trim();
                if (!string.IsNullOrWhiteSpace(tbTModificar.Text)) campos["telefono_contacto"] = tbTModificar.Text.Trim();

          
                if (campos.Count == 0)
                {
                    MessageBox.Show("No hay campos para actualizar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                bool ok = false;
                if (rbPediatra.Checked)
                {
                    ok = modificador.ModificarPediatraCampos(id, campos);
                }
                else if (rbPaciente.Checked)
                {
                    ok = modificador.ModificarPacienteCampos(id, campos);
                }
                else if (rbTutor.Checked)
                {
                    ok = modificador.ModificarTutorCampos(id, campos);
                }
                else
                {
                    MessageBox.Show("Seleccione el tipo de persona a modificar (Pediatra / Paciente / Tutor).", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (ok)
                {
                    MessageBox.Show("Datos actualizados correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("No se actualizó ningún registro. Verifique el ID y que existan los campos seleccionados.", "Resultado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al modificar datos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
