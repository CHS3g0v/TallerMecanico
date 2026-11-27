using Microsoft.Data.SqlClient;
using System.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace TallerMecanicoApp
{
    public partial class UC_Clientes : UserControl
    {
        private string connectionString = "Server=(localdb)\\MSSQLLocalDB;Database=TallerMecanicoDB;Trusted_Connection=True;";
        private Label lblTitulo;
        private TextBox txtBuscarCliente;
        private Button btnNuevoCliente;
        private DataGridView dgvClientes;

        public UC_Clientes()
        {
            InitializeComponent();
            ConstruirInterfazClientes();
            CargarClientes("");
        }

       
        //DISEÑO DE LA INTERFAZ (APARTADO CLIENTES)
        private void ConstruirInterfazClientes()
        {
            // Configuración base del UserControl
            this.Size = new Size(1060, 650);
            this.BackColor = Color.FromArgb(240, 243, 246);

            // TÍTULO DE LA SECCIÓN
            lblTitulo = new Label();
            lblTitulo.Text = "👥 Directorio de Clientes";
            lblTitulo.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(30, 35, 45);
            lblTitulo.Location = new Point(30, 25);
            lblTitulo.AutoSize = true;
            this.Controls.Add(lblTitulo);

            // BUSCADOR RÁPIDO
            txtBuscarCliente = new TextBox();
            txtBuscarCliente.Location = new Point(30, 75);
            txtBuscarCliente.Size = new Size(350, 30);
            txtBuscarCliente.Font = new Font("Segoe UI", 11);
            txtBuscarCliente.PlaceholderText = "🔎 Buscar por Nombre, Apellido o Teléfono...";
            txtBuscarCliente.TextChanged += TxtBuscarCliente_TextChanged;
            this.Controls.Add(txtBuscarCliente);

            // BOTÓN DE NUEVO CLIENTE (TALVEZ SE CAMBIE O REEMPLAZE POR EL VERDE DE NUEVA ENTRADA)
            btnNuevoCliente = new Button();
            btnNuevoCliente.Text = "+ NUEVO CLIENTE";
            // Anclado a la derecha superior del panel de contenido
            btnNuevoCliente.Location = new Point(this.Width - 210, 70);
            btnNuevoCliente.Size = new Size(180, 40);
            btnNuevoCliente.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnNuevoCliente.BackColor = Color.FromArgb(0, 123, 255); // Azul mamalon
            btnNuevoCliente.ForeColor = Color.White;
            btnNuevoCliente.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnNuevoCliente.FlatStyle = FlatStyle.Flat;
            btnNuevoCliente.Cursor = Cursors.Hand;
            btnNuevoCliente.Click += BtnNuevoCliente_Click;
            this.Controls.Add(btnNuevoCliente);

            // TABLA DE CLIENTES (CREO SE PUEDE MEJORAR)
            dgvClientes = new DataGridView();
            dgvClientes.Location = new Point(30, 135);
            dgvClientes.Size = new Size(this.Width - 60, this.Height - 165);
            dgvClientes.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvClientes.BackgroundColor = Color.White;
            dgvClientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvClientes.ReadOnly = true;
            dgvClientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvClientes.RowHeadersVisible = false;
            this.Controls.Add(dgvClientes);
        }

        

        // Método para cargar los clientes desde SQL Server (con o sin filtro)
        private void CargarClientes(string filtro)
        {
            using (SqlConnection conexion = new SqlConnection(connectionString))
            {
                try
                {
                    conexion.Open();
                    string query = @"
                        SELECT 
                            ClienteID AS [ID],
                            Nombre AS [Nombre],
                            Apellido AS [Apellido],
                            Telefono AS [Teléfono],
                            Correo AS [Correo Electrónico],
                            Direccion AS [Dirección]
                        FROM Clientes
                        WHERE Nombre LIKE @filtro OR Apellido LIKE @filtro OR Telefono LIKE @filtro";

                    SqlCommand cmd = new SqlCommand(query, conexion);
                    cmd.Parameters.AddWithValue("@filtro", "%" + filtro + "%");

                    SqlDataAdapter adaptador = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adaptador.Fill(dt);
                    dgvClientes.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al cargar los clientes: " + ex.Message, "Error de Conexión", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        // Evento que se ejecuta en tiempo real mientras escriben en el buscador
        private void TxtBuscarCliente_TextChanged(object sender, EventArgs e)
        {
            CargarClientes(txtBuscarCliente.Text.Trim());
        }

        // Evento del botón para registrar un nuevo cliente
        private void BtnNuevoCliente_Click(object sender, EventArgs e)
        {
            using (FrmNuevoCliente frm = new FrmNuevoCliente())
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    // Recargamos la tabla de clientes para que aparezca el nuevo registro al instante
                    CargarClientes("");
                }
            }
        }


    }
}
