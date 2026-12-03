using TallerMecanicoApp.Repositories;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace TallerMecanicoApp
{
    public partial class UC_Inventario : UserControl
    {
        private readonly InventarioRepository repositorio = new();

        private Label lblTitulo;
        private TextBox txtBuscarInventario;
        private Button btnNuevaRefaccion;
        private DataGridView dgvInventario;

        public UC_Inventario()
        {
            InitializeComponent();
            ConstruirInterfazInventario();
            CargarInventario("");
        }

        private void ConstruirInterfazInventario()
        {
            this.Size = new Size(1060, 650);
            this.BackColor = Color.FromArgb(240, 243, 246);

          
            lblTitulo = new Label();
            lblTitulo.Text = "📦 Control de Inventario y Refacciones";
            lblTitulo.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(30, 35, 45);
            lblTitulo.Location = new Point(30, 25);
            lblTitulo.AutoSize = true;
            this.Controls.Add(lblTitulo);

        
            txtBuscarInventario = new TextBox();
            txtBuscarInventario.Location = new Point(30, 75);
            txtBuscarInventario.Size = new Size(350, 30);
            txtBuscarInventario.Font = new Font("Segoe UI", 11);
            txtBuscarInventario.PlaceholderText = "🔎 Buscar por Nombre de Refacción o Código...";
            txtBuscarInventario.TextChanged += TxtBuscarInventario_TextChanged;
            this.Controls.Add(txtBuscarInventario);

          
            btnNuevaRefaccion = new Button();
            btnNuevaRefaccion.Text = "+ NUEVA REFACCIÓN";
            btnNuevaRefaccion.Location = new Point(this.Width - 210, 70);
            btnNuevaRefaccion.Size = new Size(180, 40);
            btnNuevaRefaccion.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnNuevaRefaccion.BackColor = Color.FromArgb(255, 140, 0); // Naranja llamativo para almacén/inventario
            btnNuevaRefaccion.ForeColor = Color.White;
            btnNuevaRefaccion.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnNuevaRefaccion.FlatStyle = FlatStyle.Flat;
            btnNuevaRefaccion.Cursor = Cursors.Hand;
            btnNuevaRefaccion.Click += BtnNuevaRefaccion_Click;
            this.Controls.Add(btnNuevaRefaccion);

       
            dgvInventario = new DataGridView();
            dgvInventario.Location = new Point(30, 135);
            dgvInventario.Size = new Size(this.Width - 60, this.Height - 165);
            dgvInventario.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvInventario.BackgroundColor = Color.White;
            dgvInventario.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvInventario.ReadOnly = true;
            dgvInventario.AllowUserToAddRows = false;
            dgvInventario.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvInventario.RowHeadersVisible = false;
            this.Controls.Add(dgvInventario);
        }

        private void CargarInventario(string filtro)
        {
            try
            {
                dgvInventario.DataSource = repositorio.Buscar(filtro);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar el inventario: " + ex.Message, "Error de conexión",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void TxtBuscarInventario_TextChanged(object sender, EventArgs e)
        {
            CargarInventario(txtBuscarInventario.Text.Trim());
        }

        private void BtnNuevaRefaccion_Click(object sender, EventArgs e)
        {
            using (FrmNuevaRefaccion frm = new FrmNuevaRefaccion())
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    CargarInventario(txtBuscarInventario.Text);
                }
            }
        }
    }
}
