using System;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace TallerMecanicoApp
{
    public partial class Form1 : Form
    {
        private string connectionString = "Server=(localdb)\\MSSQLLocalDB;Database=TallerMecanicoDB;Trusted_Connection=True;";

        public Form1()
        {
            InitializeComponent();
            ConfigurarVentana();
            ConstruirInterfazVisual();
            CargarDashboard();
            CargarDatosDashboard();
        }

        // Controles principales de la interfaz
        private Panel pnlMenu;
        private Panel pnlHeader;
        private Panel pnlContenido;
        private TextBox txtBuscadorGlobal;
        private Button btnNuevaEntrada;
        private DataGridView dgvOrdenesActivas;

        // Etiquetas para las Tarjetas KPI
        private Label lblCountAutos;
        private Label lblCountHoy;
        private Label lblCountListos;

        

        private void ConfigurarVentana()
        {
            this.Text = "AutoFix Pro - Sistema de Taller Mecánico";
            this.Size = new Size(1280, 720);
            this.MinimumSize = new Size(1024, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Maximized;
        }

        
        private void ConstruirInterfazVisual()
        {
            //MENU DE NAVEGACION
            pnlMenu = new Panel();
            pnlMenu.Dock = DockStyle.Left;
            pnlMenu.Width = 220;
            pnlMenu.BackColor = Color.FromArgb(30, 35, 45);

            Label lblLogo = new Label();
            lblLogo.Text = "🛠️ AutoFix Pro";
            lblLogo.ForeColor = Color.White;
            lblLogo.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblLogo.Dock = DockStyle.Top;
            lblLogo.Height = 70;
            lblLogo.TextAlign = ContentAlignment.MiddleCenter;
            pnlMenu.Controls.Add(lblLogo);

            // Botones del Menú Lateral
            CrearBotonMenu(pnlMenu, "🏠  Dashboard", 80);
            CrearBotonMenu(pnlMenu, "📝  Órdenes", 130);
            CrearBotonMenu(pnlMenu, "🚗  Vehículos", 180);
            CrearBotonMenu(pnlMenu, "👥  Clientes", 230);
            CrearBotonMenu(pnlMenu, "🛠️  Mantenimiento", 280);
            CrearBotonMenu(pnlMenu, "📦  Inventario", 330);
            CrearBotonMenu(pnlMenu, "📊  Reportes", 380);

            // 2. PANEL SUPERIOR
            pnlHeader = new Panel();
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Height = 70;
            pnlHeader.BackColor = Color.White;

            // Buscador Global
            txtBuscadorGlobal = new TextBox();
            txtBuscadorGlobal.Location = new Point(30, 20);
            txtBuscadorGlobal.Size = new Size(350, 30);
            txtBuscadorGlobal.Font = new Font("Segoe UI", 11);
            txtBuscadorGlobal.PlaceholderText = "🔎 Buscar por Placa, VIN o Teléfono...";
            pnlHeader.Controls.Add(txtBuscadorGlobal);

            // Botón Nueva Entrada
            btnNuevaEntrada = new Button();
            btnNuevaEntrada.Text = "+ NUEVA ENTRADA";
            btnNuevaEntrada.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnNuevaEntrada.Location = new Point(pnlHeader.Width - 210, 15);
            btnNuevaEntrada.Size = new Size(180, 40);
            btnNuevaEntrada.BackColor = Color.FromArgb(40, 167, 69); // Verde éxito
            btnNuevaEntrada.ForeColor = Color.White;
            btnNuevaEntrada.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnNuevaEntrada.FlatStyle = FlatStyle.Flat;
            btnNuevaEntrada.Cursor = Cursors.Hand;
            btnNuevaEntrada.Click += BtnNuevaEntrada_Click;
            pnlHeader.Controls.Add(btnNuevaEntrada);

            // PANEL CENTRAL 
            pnlContenido = new Panel();
            pnlContenido.Dock = DockStyle.Fill;
            pnlContenido.BackColor = Color.FromArgb(240, 243, 246);

            // Agregar los paneles principales al Formulario
            this.Controls.Add(pnlContenido);
            this.Controls.Add(pnlHeader);
            this.Controls.Add(pnlMenu);
        }

        // Método para crear los botones del menú de un lado
        private void CrearBotonMenu(Panel panel, string texto, int top)
        {
            Button btn = new Button();
            btn.Text = texto;
            btn.Location = new Point(10, top);
            btn.Size = new Size(200, 40);
            btn.BackColor = Color.Transparent;
            btn.ForeColor = Color.LightGray;
            btn.Font = new Font("Segoe UI", 10);
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.Cursor = Cursors.Hand;
            panel.Controls.Add(btn);
            btn.Click += BtnMenu_Click;
        }

        // Metodo para crear las tarjetas visuales del Dashboard (KPIs creo)
        private Panel CrearTarjetaKPI(string titulo, out Label lblValor, int left, int top, Color colorBorde)
        {
            Panel tarjeta = new Panel();
            tarjeta.Location = new Point(left, top);
            tarjeta.Size = new Size(220, 90);
            tarjeta.BackColor = Color.White;
            tarjeta.BorderStyle = BorderStyle.FixedSingle;

            // Linea de color a la izquierda
            Panel barraColor = new Panel();
            barraColor.Dock = DockStyle.Left;
            barraColor.Width = 6;
            barraColor.BackColor = colorBorde;
            tarjeta.Controls.Add(barraColor);

            Label lblTitulo = new Label();
            lblTitulo.Text = titulo;
            lblTitulo.Location = new Point(20, 15);
            lblTitulo.Size = new Size(180, 20);
            lblTitulo.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblTitulo.ForeColor = Color.DimGray;
            tarjeta.Controls.Add(lblTitulo);

            lblValor = new Label();
            lblValor.Text = "0";
            lblValor.Location = new Point(20, 40);
            lblValor.Size = new Size(180, 35);
            lblValor.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            lblValor.ForeColor = Color.Black;
            tarjeta.Controls.Add(lblValor);

            return tarjeta;
        }

        //DISEÑO DEL DASHBOARD PARA VOLVERLO A CARGAR DESDE EL MENU LATERAL (HAY QUE SIMPLIFICARLO, PERO ME DA HUEVA PENSARLE XD)
        private void CargarDashboard()
        {
            pnlContenido.Controls.Clear();
            // Resumen superior
            Panel tarjeta1 = CrearTarjetaKPI("Autos en Taller", out lblCountAutos, 30, 20, Color.FromArgb(0, 123, 255));
            Panel tarjeta2 = CrearTarjetaKPI("Entradas Hoy", out lblCountHoy, 270, 20, Color.FromArgb(40, 167, 69));
            Panel tarjeta3 = CrearTarjetaKPI("Listos para Entrega", out lblCountListos, 510, 20, Color.FromArgb(255, 193, 7));
            pnlContenido.Controls.Add(tarjeta1);
            pnlContenido.Controls.Add(tarjeta2);
            pnlContenido.Controls.Add(tarjeta3);
            // Tabla de Órdenes Activas (el DataGridView)
            dgvOrdenesActivas = new DataGridView();
            dgvOrdenesActivas.Location = new Point(30, 140);
            dgvOrdenesActivas.Size = new Size(pnlContenido.Width - 60, pnlContenido.Height - 170);
            dgvOrdenesActivas.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvOrdenesActivas.BackgroundColor = Color.White;
            dgvOrdenesActivas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOrdenesActivas.ReadOnly = true;
            dgvOrdenesActivas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            pnlContenido.Controls.Add(dgvOrdenesActivas);
            CargarDatosDashboard();
        }



        //FUNCION DE LOS BOTONES DE MENU LATERAL

        private void BtnMenu_Click(object sender, EventArgs e)
        {
            // Identificar cuál botón fue presionado
            Button btnPresionado = (Button)sender;
            string textoBoton = btnPresionado.Text;
            pnlContenido.Controls.Clear();

            // Dependiendo del botón se abre un apartado
            if (textoBoton.Contains("Dashboard"))
            {
                
                CargarDashboard();
            }
            else if (textoBoton.Contains("Órdenes"))
            {
                pnlContenido.Controls.Clear();
                UC_Ordenes ucOrdenes = new UC_Ordenes();
                ucOrdenes.Dock = DockStyle.Fill;
                pnlContenido.Controls.Add(ucOrdenes);
            }
            else if (textoBoton.Contains("Vehículos"))
            {
                pnlContenido.Controls.Clear();
                UC_Vehiculos ucVehiculos = new UC_Vehiculos();
                ucVehiculos.Dock = DockStyle.Fill;
                pnlContenido.Controls.Add(ucVehiculos);
            }
            else if (textoBoton.Contains("Clientes"))
            {
                pnlContenido.Controls.Clear();
                UC_Clientes ucClientes = new UC_Clientes();
                ucClientes.Dock = DockStyle.Fill;
                pnlContenido.Controls.Add(ucClientes);
            }
            else if (textoBoton.Contains("Mantenimiento"))
            {
                pnlContenido.Controls.Clear();
                UC_Mantenimiento ucMant = new UC_Mantenimiento();
                ucMant.Dock = DockStyle.Fill;
                pnlContenido.Controls.Add(ucMant);
            }
            else if (textoBoton.Contains("Inventario"))
            {
                pnlContenido.Controls.Clear();
                UC_Inventario ucInventario = new UC_Inventario();
                ucInventario.Dock = DockStyle.Fill;
                pnlContenido.Controls.Add(ucInventario);
            }
            else if (textoBoton.Contains("Reportes"))
            {
                MessageBox.Show("Generando Reportes del Taller...", "Navegación", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }



        // CONEXIÓN CON SQL SERVER Y CARGA DE DATOS

        private void CargarDatosDashboard()
        {
            using (SqlConnection conexion = new SqlConnection(connectionString))
            {
                try
                {
                    conexion.Open();

                    // 1. Consultar cuántos autos están activos en el taller
                    string queryKPI = "SELECT COUNT(*) FROM OrdenesServicio WHERE Estado != 'Entregado'";
                    SqlCommand cmdKPI = new SqlCommand(queryKPI, conexion);
                    int totalActivos = (int)cmdKPI.ExecuteScalar();
                    lblCountAutos.Text = totalActivos.ToString();

                    // Simulación rápida para entradas de hoy (puedes ajustar con un filtro de fecha)
                    lblCountHoy.Text = "2";
                    lblCountListos.Text = "1";

                    // 2. Cargar las órdenes activas en la tabla central
                    string queryGrid = @"
                        SELECT 
                            o.OrdenID AS [ID Orden],
                            v.Placa AS [Placa],
                            CONCAT(v.Marca, ' ', v.Modelo, ' (', v.Anio, ')') AS [Vehículo],
                            c.Nombre + ' ' + c.Apellido AS [Dueño],
                            o.KilometrajeEntrada AS [Kilometraje],
                            o.FallaReportada AS [Falla Reportada],
                            o.Estado AS [Estado Actual]
                        FROM OrdenesServicio o
                        INNER JOIN Vehiculos v ON o.VehiculoID = v.VehiculoID
                        INNER JOIN Clientes c ON v.ClienteID = c.ClienteID
                        WHERE o.Estado != 'Entregado'";

                    SqlDataAdapter adaptador = new SqlDataAdapter(queryGrid, conexion);
                    DataTable dt = new DataTable();
                    adaptador.Fill(dt);
                    dgvOrdenesActivas.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("No se pudo conectar a la base de datos SQL Server: " + ex.Message,
                                    "Error de Conexión", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }


        private void BtnNuevaEntrada_Click(object sender, EventArgs e)
        {
            // Abrimos el formulario de registro de manera modal
            FrmNuevaEntrada frm = new FrmNuevaEntrada();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                // Si el usuario guardó con éxito, recargamos las tarjetas KPI y la tabla de órdenes en tiempo real
                CargarDatosDashboard();
            }
        }

    }
}
