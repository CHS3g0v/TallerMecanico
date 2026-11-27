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
    public partial class UC_Ordenes : UserControl
    {
        // ⚠️ Asegúrate de usar tu cadena de conexión correcta
        private string connectionString = "Server=(localdb)\\MSSQLLocalDB;Database=TallerMecanicoDB;Trusted_Connection=True;";

        private Label lblTitulo;
        private TextBox txtBuscarOrden;
        private Button btnNuevaEntrada;
        private DataGridView dgvOrdenes;

        public UC_Ordenes()
        {
            InitializeComponent();
            ConstruirInterfazOrdenes();
            CargarOrdenes("");
        }

        // =========================================================================
        // DISEÑO PROGRAMÁTICO DE LA VISTA DE ÓRDENES
        // =========================================================================
        private void ConstruirInterfazOrdenes()
        {
            // Configuración base del UserControl
            this.Size = new Size(1060, 650);
            this.BackColor = Color.FromArgb(240, 243, 246);

            // TÍTULO DE LA SECCIÓN
            lblTitulo = new Label();
            lblTitulo.Text = "📝 Gestión de Órdenes de Servicio";
            lblTitulo.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(30, 35, 45);
            lblTitulo.Location = new Point(30, 25);
            lblTitulo.AutoSize = true;
            this.Controls.Add(lblTitulo);

            // BUSCADOR RÁPIDO
            txtBuscarOrden = new TextBox();
            txtBuscarOrden.Location = new Point(30, 75);
            txtBuscarOrden.Size = new Size(350, 30);
            txtBuscarOrden.Font = new Font("Segoe UI", 11);
            txtBuscarOrden.PlaceholderText = "🔎 Buscar por Placa, Cliente o Estado...";
            txtBuscarOrden.TextChanged += TxtBuscarOrden_TextChanged;
            this.Controls.Add(txtBuscarOrden);

           
            // TABLA DE ÓRDENES (DATAGRIDVIEW)
            dgvOrdenes = new DataGridView();
            dgvOrdenes.Location = new Point(30, 135);
            dgvOrdenes.Size = new Size(this.Width - 60, this.Height - 165);
            dgvOrdenes.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvOrdenes.BackgroundColor = Color.White;
            dgvOrdenes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOrdenes.ReadOnly = true;
            dgvOrdenes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOrdenes.RowHeadersVisible = false;
            this.Controls.Add(dgvOrdenes);
        }

        // =========================================================================
        // LÓGICA DE BASE DE DATOS Y EVENTOS
        // =========================================================================

        // Carga las órdenes haciendo JOIN con Vehículos y Clientes
        private void CargarOrdenes(string filtro)
        {
            using (SqlConnection conexion = new SqlConnection(connectionString))
            {
                try
                {
                    conexion.Open();
                    string query = @"
                        SELECT 
                            o.OrdenID AS [Nº Orden],
                            v.Placa AS [Placa Vehículo],
                            CONCAT(c.Nombre, ' ', c.Apellido) AS [Cliente],
                            o.KilometrajeEntrada AS [KM Entrada],
                            o.FallaReportada AS [Falla Reportada],
                            o.Estado AS [Estado],
                            o.FechaEntrada AS [Fecha de Entrada]
                        FROM OrdenesServicio o
                        INNER JOIN Vehiculos v ON o.VehiculoID = v.VehiculoID
                        INNER JOIN Clientes c ON v.ClienteID = c.ClienteID
                        WHERE v.Placa LIKE @filtro 
                           OR c.Nombre LIKE @filtro 
                           OR c.Apellido LIKE @filtro 
                           OR o.Estado LIKE @filtro
                        ORDER BY o.FechaEntrada DESC";

                    SqlCommand cmd = new SqlCommand(query, conexion);
                    cmd.Parameters.AddWithValue("@filtro", "%" + filtro + "%");

                    SqlDataAdapter adaptador = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adaptador.Fill(dt);
                    dgvOrdenes.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al cargar las órdenes de servicio: " + ex.Message, "Error de Conexión", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        // Filtrado en tiempo real
        private void TxtBuscarOrden_TextChanged(object sender, EventArgs e)
        {
            CargarOrdenes(txtBuscarOrden.Text.Trim());
        }

        // Abre el formulario de Nueva Entrada que programamos anteriormente
        private void BtnNuevaEntrada_Click(object sender, EventArgs e)
        {
            using (FrmNuevaEntrada frm = new FrmNuevaEntrada())
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    // Si se guardó con éxito, actualizamos la tabla de órdenes al instante
                    CargarOrdenes("");
                }
            }
        }
    }
}
