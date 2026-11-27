using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using Microsoft.Data.SqlClient;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace TallerMecanicoApp
{
    public partial class UC_Vehiculos : UserControl
    {
       
        private string connectionString = "Server=(localdb)\\MSSQLLocalDB;Database=TallerMecanicoDB;Trusted_Connection=True;";

        private Label lblTitulo;
        private TextBox txtBuscarVehiculo;
        private Button btnNuevoVehiculo;
        private DataGridView dgvVehiculos;

        public UC_Vehiculos()
        {
            InitializeComponent();
            ConstruirInterfazVehiculos();
            CargarVehiculos("");
        }

        // =========================================================================
        // DISEÑO PROGRAMÁTICO DE LA VISTA DE VEHÍCULOS
        // =========================================================================
        private void ConstruirInterfazVehiculos()
        {
            // Configuración base del UserControl
            this.Size = new Size(1060, 650);
            this.BackColor = Color.FromArgb(240, 243, 246);

            // TÍTULO DE LA SECCIÓN
            lblTitulo = new Label();
            lblTitulo.Text = "🚗 Base de Datos de Vehículos";
            lblTitulo.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(30, 35, 45);
            lblTitulo.Location = new Point(30, 25);
            lblTitulo.AutoSize = true;
            this.Controls.Add(lblTitulo);

            // BUSCADOR , no se si quitarlo
            txtBuscarVehiculo = new TextBox();
            txtBuscarVehiculo.Location = new Point(30, 75);
            txtBuscarVehiculo.Size = new Size(350, 30);
            txtBuscarVehiculo.Font = new Font("Segoe UI", 11);
            txtBuscarVehiculo.PlaceholderText = "🔎 Buscar por Placa, VIN, Marca o Dueño...";
            txtBuscarVehiculo.TextChanged += TxtBuscarVehiculo_TextChanged;
            this.Controls.Add(txtBuscarVehiculo);

            // BOTÓN DE NUEVO VEHÍCULO
            btnNuevoVehiculo = new Button();
            btnNuevoVehiculo.Text = "+ NUEVO VEHÍCULO";
            btnNuevoVehiculo.Location = new Point(this.Width - 210, 70);
            btnNuevoVehiculo.Size = new Size(180, 40);
            btnNuevoVehiculo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnNuevoVehiculo.BackColor = Color.FromArgb(40, 167, 69); // Verde éxito distintivo para autos
            btnNuevoVehiculo.ForeColor = Color.White;
            btnNuevoVehiculo.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnNuevoVehiculo.FlatStyle = FlatStyle.Flat;
            btnNuevoVehiculo.Cursor = Cursors.Hand;
            btnNuevoVehiculo.Click += BtnNuevoVehiculo_Click;
            this.Controls.Add(btnNuevoVehiculo);

            // TABLA DE VEHÍCULOS (DATAGRIDVIEW)
            dgvVehiculos = new DataGridView();
            dgvVehiculos.Location = new Point(30, 135);
            dgvVehiculos.Size = new Size(this.Width - 60, this.Height - 165);
            dgvVehiculos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvVehiculos.BackgroundColor = Color.White;
            dgvVehiculos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvVehiculos.ReadOnly = true;
            dgvVehiculos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvVehiculos.RowHeadersVisible = false;
            this.Controls.Add(dgvVehiculos);
        }

        // =========================================================================
        // LÓGICA DE BASE DE DATOS Y EVENTOS
        // =========================================================================

        // Método para cargar los vehículos desde SQL Server haciendo JOIN con Clientes
        private void CargarVehiculos(string filtro)
        {
            using (SqlConnection conexion = new SqlConnection(connectionString))
            {
                try
                {
                    conexion.Open();
                    string query = @"
                        SELECT 
                            v.VehiculoID AS [ID],
                            v.Placa AS [Placa],
                            v.Marca AS [Marca],
                            v.Modelo AS [Modelo],
                            v.Anio AS [Año],
                            v.Color AS [Color],
                            v.VIN AS [Número VIN],
                            CONCAT(c.Nombre, ' ', c.Apellido) AS [Dueño]
                        FROM Vehiculos v
                        INNER JOIN Clientes c ON v.ClienteID = c.ClienteID
                        WHERE v.Placa LIKE @filtro 
                           OR v.Marca LIKE @filtro 
                           OR v.Modelo LIKE @filtro 
                           OR v.VIN LIKE @filtro 
                           OR c.Nombre LIKE @filtro 
                           OR c.Apellido LIKE @filtro";

                    SqlCommand cmd = new SqlCommand(query, conexion);
                    cmd.Parameters.AddWithValue("@filtro", "%" + filtro + "%");

                    SqlDataAdapter adaptador = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adaptador.Fill(dt);
                    dgvVehiculos.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al cargar los vehículos: " + ex.Message, "Error de Conexión", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        // Evento que filtra la tabla en tiempo real conforme el usuario escribe
        private void TxtBuscarVehiculo_TextChanged(object sender, EventArgs e)
        {
            CargarVehiculos(txtBuscarVehiculo.Text.Trim());
        }

        // Evento del botón para registrar un nuevo vehículo
        private void BtnNuevoVehiculo_Click(object sender, EventArgs e)
        {
            using (FrmRegistroExpress frm = new FrmRegistroExpress())
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    // Si el usuario guardó con éxito, recargamos la tabla de vehículos
                    // para que el nuevo auto aparezca inmediatamente en pantalla
                    CargarVehiculos("");
                }
            }
        }
    }
}
