using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace TallerMecanicoApp
{
    public partial class FrmNuevaEntrada : Form
    {
        // ⚠️ Asegúrate de usar tu cadena de conexión correcta
        private string connectionString = "Server=(localdb)\\MSSQLLocalDB;Database=TallerMecanicoDB;Trusted_Connection=True;";

        // Controles visuales del formulario
        private ComboBox cmbVehiculos;
        private TextBox txtKilometraje;
        private TextBox txtFallaReportada;
        private ComboBox cmbEstado;
        private Button btnNuevoAutoExpress; // ➕ Botón rápido para nuevo auto
        private Button btnGuardar;
        private Button btnCancelar;

        // Panel y Label para mostrar las recomendaciones automáticas de la BD
        private Label lblRecomendacionTitulo;
        private Label lblRecomendacionContenido;

        public FrmNuevaEntrada()
        {
            InitializeComponent();
            ConfigurarVentana();
            ConstruirInterfazFormulario();
            CargarVehiculosCombo();
        }

        private void ConfigurarVentana()
        {
            this.Text = "Registrar Nueva Entrada al Taller";
            this.Size = new Size(550, 540);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.FromArgb(240, 243, 246);
        }

        // =========================================================================
        // DISEÑO VISUAL DEL FORMULARIO DE NUEVA ENTRADA
        // =========================================================================
        private void ConstruirInterfazFormulario()
        {
            int labelLeft = 30;
            int controlLeft = 180;
            int topActual = 30;
            int salto = 55;

            // 1. Vehículo (ComboBox desplegable)
            Label lblVehiculo = CrearLabel("Vehículo:", labelLeft, topActual);
            cmbVehiculos = new ComboBox();
            cmbVehiculos.Location = new Point(controlLeft, topActual - 3);
            cmbVehiculos.Size = new Size(310, 30);
            cmbVehiculos.Font = new Font("Segoe UI", 10);
            cmbVehiculos.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbVehiculos.SelectedIndexChanged += CmbVehiculos_SelectedIndexChanged;
            this.Controls.Add(lblVehiculo);
            this.Controls.Add(cmbVehiculos);

            topActual += salto;

            // ➕ Botón rápido para agregar vehículo al vuelo
            btnNuevoAutoExpress = new Button();
            btnNuevoAutoExpress.Text = "➕";
            btnNuevoAutoExpress.Location = new Point(controlLeft + 265, topActual - 4);
            btnNuevoAutoExpress.Size = new Size(45, 31);
            btnNuevoAutoExpress.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnNuevoAutoExpress.BackColor = Color.FromArgb(0, 123, 255);
            btnNuevoAutoExpress.ForeColor = Color.White;
            btnNuevoAutoExpress.FlatStyle = FlatStyle.Flat;
            btnNuevoAutoExpress.Cursor = Cursors.Hand;
            btnNuevoAutoExpress.Click += BtnNuevoAutoExpress_Click;
            btnNuevoAutoExpress.AccessibleName = "Registrar nuevo vehículo";

            this.Controls.Add(lblVehiculo);
            this.Controls.Add(cmbVehiculos);
            this.Controls.Add(btnNuevoAutoExpress);

            topActual += salto;

            // 2. Kilometraje de Entrada
            Label lblKm = CrearLabel("Kilometraje:", labelLeft, topActual);
            txtKilometraje = new TextBox();
            txtKilometraje.Location = new Point(controlLeft, topActual - 3);
            txtKilometraje.Size = new Size(310, 30);
            txtKilometraje.Font = new Font("Segoe UI", 10);
            txtKilometraje.TextChanged += TxtKilometraje_TextChanged; // Para refrescar recomendaciones en tiempo real
            this.Controls.Add(lblKm);
            this.Controls.Add(txtKilometraje);

            topActual += salto;

            // 3. Falla Reportada (Multiline TextBox)
            Label lblFalla = CrearLabel("Falla Reportada:", labelLeft, topActual);
            txtFallaReportada = new TextBox();
            txtFallaReportada.Location = new Point(controlLeft, topActual - 3);
            txtFallaReportada.Size = new Size(310, 80);
            txtFallaReportada.Font = new Font("Segoe UI", 10);
            txtFallaReportada.Multiline = true;
            this.Controls.Add(lblFalla);
            this.Controls.Add(txtFallaReportada);

            topActual += salto + 35; // Espacio extra por ser multilínea

            // 4. Estado Inicial de la Orden
            Label lblEstado = CrearLabel("Estado Inicial:", labelLeft, topActual);
            cmbEstado = new ComboBox();
            cmbEstado.Location = new Point(controlLeft, topActual - 3);
            cmbEstado.Size = new Size(310, 30);
            cmbEstado.Font = new Font("Segoe UI", 10);
            cmbEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEstado.Items.AddRange(new string[] { "Recibido", "En Diagnóstico", "En Reparación", "Listo para Entrega" });
            cmbEstado.SelectedIndex = 0; // Predeterminado: Recibido
            this.Controls.Add(lblEstado);
            this.Controls.Add(cmbEstado);

            topActual += salto;

            // 5. CAJA DE RECOMENDACIÓN AUTOMÁTICA (SQL Server integration)
            Panel pnlRecomendacion = new Panel();
            pnlRecomendacion.Location = new Point(30, topActual);
            pnlRecomendacion.Size = new Size(460, 80);
            pnlRecomendacion.BackColor = Color.FromArgb(255, 243, 205); // Tono alerta suave (amarillo claro)
            pnlRecomendacion.BorderStyle = BorderStyle.FixedSingle;

            lblRecomendacionTitulo = new Label();
            lblRecomendacionTitulo.Text = "💡 Recomendación de Mantenimiento Preventivo:";
            lblRecomendacionTitulo.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblRecomendacionTitulo.ForeColor = Color.FromArgb(133, 100, 4);
            lblRecomendacionTitulo.Location = new Point(10, 8);
            lblRecomendacionTitulo.Size = new Size(440, 20);
            pnlRecomendacion.Controls.Add(lblRecomendacionTitulo);

            lblRecomendacionContenido = new Label();
            lblRecomendacionContenido.Text = "Seleccione un vehículo e ingrese el kilometraje.";
            lblRecomendacionContenido.Font = new Font("Segoe UI", 9);
            lblRecomendacionContenido.ForeColor = Color.FromArgb(51, 51, 51);
            lblRecomendacionContenido.Location = new Point(10, 30);
            lblRecomendacionContenido.Size = new Size(440, 45);
            pnlRecomendacion.Controls.Add(lblRecomendacionContenido);

            this.Controls.Add(pnlRecomendacion);

            topActual += 95;

            // 6. Botones de Acción (Guardar y Cancelar)
            btnGuardar = new Button();
            btnGuardar.Text = "Registrar Entrada";
            btnGuardar.Location = new Point(280, topActual);
            btnGuardar.Size = new Size(160, 40);
            btnGuardar.BackColor = Color.FromArgb(40, 167, 69);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.Cursor = Cursors.Hand;
            btnGuardar.Click += BtnGuardar_Click;
            this.Controls.Add(btnGuardar);

            btnCancelar = new Button();
            btnCancelar.Text = "Cancelar";
            btnCancelar.Location = new Point(110, topActual);
            btnCancelar.Size = new Size(150, 40);
            btnCancelar.BackColor = Color.FromArgb(108, 117, 125);
            btnCancelar.ForeColor = Color.White;
            btnCancelar.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.Cursor = Cursors.Hand;
            btnCancelar.Click += (s, e) => this.Close();
            this.Controls.Add(btnCancelar);
        }

        private Label CrearLabel(string texto, int left, int top)
        {
            Label lbl = new Label();
            lbl.Text = texto;
            lbl.Location = new Point(left, top);
            lbl.Size = new Size(140, 25);
            lbl.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lbl.ForeColor = Color.FromArgb(60, 60, 60);
            return lbl;
        }

        // =========================================================================
        // LÓGICA DE DATOS Y CONEXIÓN A SQL SERVER
        // =========================================================================

        // Llena el ComboBox con los vehículos existentes en la base de datos
        private void CargarVehiculosCombo(int seleccionarVehiculoID = -1)
        {
            using (SqlConnection conexion = new SqlConnection(connectionString))
            {
                try
                {
                    conexion.Open();
                    string query = "SELECT VehiculoID, CONCAT(Placa, ' - ', Marca, ' ', Modelo, ' (', Anio, ')') AS Descripcion FROM Vehiculos";
                    SqlCommand cmd = new SqlCommand(query, conexion);
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    cmbVehiculos.DataSource = dt;
                    cmbVehiculos.DisplayMember = "Descripcion";
                    cmbVehiculos.ValueMember = "VehiculoID";

                    // Si le pasamos un ID específico, lo selecciona automáticamente en la lista
                    if (seleccionarVehiculoID != -1)
                    {
                        cmbVehiculos.SelectedValue = seleccionarVehiculoID;
                    }
                    else
                    {
                        cmbVehiculos.SelectedIndex = -1;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al cargar los vehículos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        // ➕ Evento del botón exprés para registrar un vehículo nuevo al vuelo
        private void BtnNuevoAutoExpress_Click(object sender, EventArgs e)
        {
            using (FrmRegistroExpress frmExpress = new FrmRegistroExpress())
            {
                if (frmExpress.ShowDialog() == DialogResult.OK)
                {
                    // Recargamos el combo y seleccionamos automáticamente el ID del nuevo auto creado
                    int nuevoID = frmExpress.UltimoVehiculoIDCreado;
                    CargarVehiculosCombo(nuevoID);
                }
            }
        }

        // Consulta inteligente a SQL Server para buscar si el vehículo requiere mantenimiento preventivo
        private void VerificarRecomendacionMantenimiento()
        {
            if (cmbVehiculos.SelectedValue == null || !int.TryParse(txtKilometraje.Text.Trim(), out int kmActual))
            {
                lblRecomendacionContenido.Text = "Ingrese un kilometraje válido para verificar el mantenimiento.";
                return;
            }

            int vehiculoID = Convert.ToInt32(cmbVehiculos.SelectedValue);

            using (SqlConnection conexion = new SqlConnection(connectionString))
            {
                try
                {
                    conexion.Open();

                    // Obtenemos primero la Marca y Modelo del vehículo seleccionado
                    string queryAuto = "SELECT Marca, Modelo FROM Vehiculos WHERE VehiculoID = @vehiculoID";
                    SqlCommand cmdAuto = new SqlCommand(queryAuto, conexion);
                    cmdAuto.Parameters.AddWithValue("@vehiculoID", vehiculoID);

                    string marca = "";
                    string modelo = "";
                    using (SqlDataReader reader = cmdAuto.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            marca = reader["Marca"].ToString();
                            modelo = reader["Modelo"].ToString();
                        }
                    }

                    // Consultamos el catálogo de mantenimiento preventivo para ese auto y kilometraje cercano
                    string queryMantenimiento = @"
                        SELECT TOP 1 ServicioSugerido, RefaccionesRequeridas 
                        FROM CatalogoMantenimiento 
                        WHERE Marca = @marca AND Modelo = @modelo AND KilometrajeIntervalo <= @km 
                        ORDER BY KilometrajeIntervalo DESC";

                    SqlCommand cmdMant = new SqlCommand(queryMantenimiento, conexion);
                    cmdMant.Parameters.AddWithValue("@marca", marca);
                    cmdMant.Parameters.AddWithValue("@modelo", modelo);
                    cmdMant.Parameters.AddWithValue("@km", kmActual);

                    using (SqlDataReader readerMant = cmdMant.ExecuteReader())
                    {
                        if (readerMant.Read())
                        {
                            string servicio = readerMant["ServicioSugerido"].ToString();
                            string refacciones = readerMant["RefaccionesRequeridas"].ToString();
                            lblRecomendacionContenido.Text = $"• Servicio: {servicio}\n• Refacciones: {refacciones}";
                        }
                        else
                        {
                            lblRecomendacionContenido.Text = "No hay mantenimientos preventivos programados para este kilometraje.";
                        }
                    }
                }
                catch (Exception ex)
                {
                    lblRecomendacionContenido.Text = "Error al consultar recomendaciones.";
                }
            }
        }

        private void CmbVehiculos_SelectedIndexChanged(object sender, EventArgs e)
        {
            VerificarRecomendacionMantenimiento();
        }

        private void TxtKilometraje_TextChanged(object sender, EventArgs e)
        {
            VerificarRecomendacionMantenimiento();
        }

        // Botón para guardar la nueva orden de servicio en la base de datos
        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            if (cmbVehiculos.SelectedIndex == -1 || string.IsNullOrWhiteSpace(txtKilometraje.Text) || string.IsNullOrWhiteSpace(txtFallaReportada.Text))
            {
                MessageBox.Show("Por favor, complete todos los campos obligatorios.", "Campos incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtKilometraje.Text.Trim(), out int kmEntrada))
            {
                MessageBox.Show("El kilometraje debe ser un número válido.", "Error de formato", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int vehiculoID = Convert.ToInt32(cmbVehiculos.SelectedValue);
            string falla = txtFallaReportada.Text.Trim();
            string estado = cmbEstado.SelectedItem.ToString();

            using (SqlConnection conexion = new SqlConnection(connectionString))
            {
                try
                {
                    conexion.Open();
                    string queryInsert = @"
                        INSERT INTO OrdenesServicio (VehiculoID, KilometrajeEntrada, FallaReportada, DiagnosticoTecnico, Estado) 
                        VALUES (@vehiculoID, @km, @falla, 'Pendiente de diagnóstico', @estado)";

                    SqlCommand cmd = new SqlCommand(queryInsert, conexion);
                    cmd.Parameters.AddWithValue("@vehiculoID", vehiculoID);
                    cmd.Parameters.AddWithValue("@km", kmEntrada);
                    cmd.Parameters.AddWithValue("@falla", falla);
                    cmd.Parameters.AddWithValue("@estado", estado);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("¡Orden de servicio registrada exitosamente!", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK; // Indica que se guardó correctamente
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al registrar la orden: " + ex.Message, "Error de Base de Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
