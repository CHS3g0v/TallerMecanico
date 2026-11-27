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
    public partial class FrmNuevoMantenimiento : Form
    {
        private string connectionString = "Server=(localdb)\\MSSQLLocalDB;Database=TallerMecanicoDB;Trusted_Connection=True;";

        private TextBox txtMarca;
        private TextBox txtModelo;
        private TextBox txtKilometraje;
        private TextBox txtServicio;
        private TextBox txtRefacciones;
        private Button btnGuardar;
        private Button btnCancelar;

        public FrmNuevoMantenimiento()
        {
            InitializeComponent();
            ConfigurarVentana();
            ConstruirInterfaz();
        }

        private void ConfigurarVentana()
        {
            this.Text = "Registrar Parámetro de Mantenimiento Preventivo";
            this.Size = new Size(500, 480);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.FromArgb(240, 243, 246);
        }

        private void ConstruirInterfaz()
        {
            int labelLeft = 30;
            int controlLeft = 170;
            int topActual = 30;
            int salto = 45;

            // 1. Marca
            CrearCampo("Marca *:", txtMarca = new TextBox(), labelLeft, controlLeft, ref topActual, salto);

            // 2. Modelo
            CrearCampo("Modelo *:", txtModelo = new TextBox(), labelLeft, controlLeft, ref topActual, salto);

            // 3. Kilometraje Intervalo
            CrearCampo("Intervalo (KM) *:", txtKilometraje = new TextBox(), labelLeft, controlLeft, ref topActual, salto);

            // 4. Servicio Sugerido
            CrearCampo("Servicio Sugerido *:", txtServicio = new TextBox(), labelLeft, controlLeft, ref topActual, salto);

            // 5. Refacciones Requeridas (Multiline)
            Label lblRef = new Label() { Text = "Refacciones *:", Location = new Point(labelLeft, topActual), Size = new Size(130, 20), Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            txtRefacciones = new TextBox() { Location = new Point(controlLeft, topActual - 2), Size = new Size(270, 70), Multiline = true, Font = new Font("Segoe UI", 10) };
            this.Controls.Add(lblRef);
            this.Controls.Add(txtRefacciones);

            topActual += 90;

            // Botones de acción
            btnGuardar = new Button();
            btnGuardar.Text = "Guardar Regla";
            btnGuardar.Location = new Point(280, topActual);
            btnGuardar.Size = new Size(160, 40);
            btnGuardar.BackColor = Color.FromArgb(23, 162, 184);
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

        private void CrearCampo(string etiqueta, TextBox textBox, int labelLeft, int controlLeft, ref int top, int salto)
        {
            Label lbl = new Label() { Text = etiqueta, Location = new Point(labelLeft, top), Size = new Size(130, 20), Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            textBox.Location = new Point(controlLeft, top - 2);
            textBox.Size = new Size(270, 25);
            textBox.Font = new Font("Segoe UI", 10);
            this.Controls.Add(lbl);
            this.Controls.Add(textBox);
            top += salto;
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMarca.Text) ||
                string.IsNullOrWhiteSpace(txtModelo.Text) ||
                string.IsNullOrWhiteSpace(txtKilometraje.Text) ||
                string.IsNullOrWhiteSpace(txtServicio.Text) ||
                string.IsNullOrWhiteSpace(txtRefacciones.Text))
            {
                MessageBox.Show("Por favor complete todos los campos requeridos.", "Campos incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtKilometraje.Text.Trim(), out int kmIntervalo))
            {
                MessageBox.Show("El kilometraje debe ser un valor numérico.", "Error de formato", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection conexion = new SqlConnection(connectionString))
            {
                try
                {
                    conexion.Open();
                    string query = @"
                        INSERT INTO CatalogoMantenimiento (Marca, Modelo, KilometrajeIntervalo, ServicioSugerido, RefaccionesRequeridas)
                        VALUES (@marca, @modelo, @km, @servicio, @refacciones)";

                    SqlCommand cmd = new SqlCommand(query, conexion);
                    cmd.Parameters.AddWithValue("@marca", txtMarca.Text.Trim());
                    cmd.Parameters.AddWithValue("@modelo", txtModelo.Text.Trim());
                    cmd.Parameters.AddWithValue("@km", kmIntervalo);
                    cmd.Parameters.AddWithValue("@servicio", txtServicio.Text.Trim());
                    cmd.Parameters.AddWithValue("@refacciones", txtRefacciones.Text.Trim());

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("¡Regla de mantenimiento registrada exitosamente!", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al guardar en el catálogo: " + ex.Message, "Error de BD", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
