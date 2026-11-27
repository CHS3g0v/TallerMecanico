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
    public partial class FrmNuevaRefaccion : Form
    {
        private string connectionString = "Server=(localdb)\\MSSQLLocalDB;Database=TallerMecanicoDB;Trusted_Connection=True;";

        private TextBox txtCodigo;
        private TextBox txtNombre;
        private TextBox txtStock;
        private TextBox txtPrecioCompra;
        private TextBox txtPrecioVenta;
        private TextBox txtUbicacion;
        private Button btnGuardar;
        private Button btnCancelar;

        public FrmNuevaRefaccion()
        {
            InitializeComponent();
            ConfigurarVentana();
            ConstruirInterfaz();
        }

        private void ConfigurarVentana()
        {
            this.Text = "Registrar Nueva Refacción en Almacén";
            this.Size = new Size(480, 500);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.FromArgb(240, 243, 246);
        }

        private void ConstruirInterfaz()
        {
            int labelLeft = 30;
            int controlLeft = 160;
            int topActual = 30;
            int salto = 45;

            // 1. Código SKU
            CrearCampo("Código SKU *:", txtCodigo = new TextBox(), labelLeft, controlLeft, ref topActual, salto);

            // 2. Nombre de la Pieza
            CrearCampo("Nombre/Pieza *:", txtNombre = new TextBox(), labelLeft, controlLeft, ref topActual, salto);

            // 3. Stock Inicial
            CrearCampo("Stock Inicial *:", txtStock = new TextBox(), labelLeft, controlLeft, ref topActual, salto);

            // 4. Precio de Compra
            CrearCampo("Precio Compra *:", txtPrecioCompra = new TextBox(), labelLeft, controlLeft, ref topActual, salto);

            // 5. Precio de Venta
            CrearCampo("Precio Venta *:", txtPrecioVenta = new TextBox(), labelLeft, controlLeft, ref topActual, salto);

            // 6. Ubicación (Anaquel/Estante)
            CrearCampo("Ubicación:", txtUbicacion = new TextBox(), labelLeft, controlLeft, ref topActual, salto);

            topActual += 15;

            // Botones de acción
            btnGuardar = new Button();
            btnGuardar.Text = "Guardar Refacción";
            btnGuardar.Location = new Point(270, topActual);
            btnGuardar.Size = new Size(160, 40);
            btnGuardar.BackColor = Color.FromArgb(255, 140, 0);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.Cursor = Cursors.Hand;
            btnGuardar.Click += BtnGuardar_Click;
            this.Controls.Add(btnGuardar);

            btnCancelar = new Button();
            btnCancelar.Text = "Cancelar";
            btnCancelar.Location = new Point(100, topActual);
            btnCancelar.Size = new Size(150, 40);
            btnCancelar.BackColor = Color.FromArgb(108, 117, 125);
            btnCancelar.ForeColor = Color.White;
            btnCancelar.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.Cursor = Cursors.Hand;
            btnCancelar.Click += (s, e) => this.Close();
            this.Controls.Add(btnCancelar);
        }

        private void CrearCampo(string etiqueta, TextBox textBox, int labelLeft, int controlLeft, ref int top, int salto)
        {
            Label lbl = new Label() { Text = etiqueta, Location = new Point(labelLeft, top), Size = new Size(120, 20), Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            textBox.Location = new Point(controlLeft, top - 2);
            textBox.Size = new Size(270, 25);
            textBox.Font = new Font("Segoe UI", 10);
            this.Controls.Add(lbl);
            this.Controls.Add(textBox);
            top += salto;
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCodigo.Text) ||
                string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtStock.Text) ||
                string.IsNullOrWhiteSpace(txtPrecioCompra.Text) ||
                string.IsNullOrWhiteSpace(txtPrecioVenta.Text))
            {
                MessageBox.Show("Por favor complete los campos obligatorios.", "Campos incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtStock.Text.Trim(), out int stock) ||
                !decimal.TryParse(txtPrecioCompra.Text.Trim(), out decimal pCompra) ||
                !decimal.TryParse(txtPrecioVenta.Text.Trim(), out decimal pVenta))
            {
                MessageBox.Show("El stock y los precios deben ser valores numéricos válidos.", "Error de formato", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection conexion = new SqlConnection(connectionString))
            {
                try
                {
                    conexion.Open();
                    string query = @"
                        INSERT INTO Inventario (CodigoRefaccion, Nombre, StockActual, PrecioCompra, PrecioVenta, Ubicacion)
                        VALUES (@codigo, @nombre, @stock, @pCompra, @pVenta, @ubicacion)";

                    SqlCommand cmd = new SqlCommand(query, conexion);
                    cmd.Parameters.AddWithValue("@codigo", txtCodigo.Text.Trim().ToUpper());
                    cmd.Parameters.AddWithValue("@nombre", txtNombre.Text.Trim());
                    cmd.Parameters.AddWithValue("@stock", stock);
                    cmd.Parameters.AddWithValue("@pCompra", pCompra);
                    cmd.Parameters.AddWithValue("@pVenta", pVenta);
                    cmd.Parameters.AddWithValue("@ubicacion", string.IsNullOrWhiteSpace(txtUbicacion.Text) ? (object)DBNull.Value : txtUbicacion.Text.Trim());

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("¡Refacción registrada exitosamente en el inventario!", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al guardar la refacción: " + ex.Message, "Error de BD", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
