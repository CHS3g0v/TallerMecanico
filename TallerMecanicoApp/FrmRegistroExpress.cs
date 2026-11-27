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
    public partial class FrmRegistroExpress : Form
    {
        private string connectionString = "Server=(localdb)\\MSSQLLocalDB;Database=TallerMecanicoDB;Trusted_Connection=True;";
        public int UltimoVehiculoIDCreado { get; private set; } = -1;

        private ComboBox cmbClientes;
        private TextBox txtPlaca, txtMarca, txtModelo, txtAnio, txtColor, txtVin;
        private Button btnGuardar;

        public FrmRegistroExpress()
        {
            InitializeComponent();
            this.Text = "Registro Rápido de Vehículo";
            this.Size = new Size(450, 480);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.FromArgb(240, 243, 246);

            ConstruirUI();
            CargarClientesCombo();
        }

        private void ConstruirUI()
        {
            int top = 20;
            CrearCampo("Cliente ID:", cmbClientes = new ComboBox(), ref top);
            cmbClientes.DropDownStyle = ComboBoxStyle.DropDownList;

            CrearCampo("Placa:", txtPlaca = new TextBox(), ref top);
            CrearCampo("Marca:", txtMarca = new TextBox(), ref top);
            CrearCampo("Modelo:", txtModelo = new TextBox(), ref top);
            CrearCampo("Año:", txtAnio = new TextBox(), ref top);
            CrearCampo("Color:", txtColor = new TextBox(), ref top);
            CrearCampo("VIN:", txtVin = new TextBox(), ref top);

            btnGuardar = new Button() { Text = "Guardar y Seleccionar", Location = new Point(140, top + 15), Size = new Size(180, 35), BackColor = Color.FromArgb(40, 167, 69), ForeColor = Color.White, Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            btnGuardar.Click += BtnGuardar_Click;
            this.Controls.Add(btnGuardar);
        }

        private void CrearCampo(string etiqueta, Control control, ref int top)
        {
            Label lbl = new Label() { Text = etiqueta, Location = new Point(30, top), Size = new Size(100, 20), Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            control.Location = new Point(140, top - 2);
            control.Size = new Size(250, 25);
            this.Controls.Add(lbl);
            this.Controls.Add(control);
            top += 40;
        }

        private void CargarClientesCombo()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter("SELECT ClienteID, CONCAT(Nombre, ' ', Apellido) AS NombreCompleto FROM Clientes", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cmbClientes.DataSource = dt;
                cmbClientes.DisplayMember = "NombreCompleto";
                cmbClientes.ValueMember = "ClienteID";
            }
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            if (cmbClientes.SelectedValue == null || string.IsNullOrWhiteSpace(txtPlaca.Text) || string.IsNullOrWhiteSpace(txtMarca.Text))
            {
                MessageBox.Show("Complete los campos obligatorios (Cliente, Placa, Marca).", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                // SELECT SCOPE_IDENTITY() para capturar exactamente el ID autoincrementable que se acaba de generar
                string query = @"
                    INSERT INTO Vehiculos (ClienteID, Placa, Marca, Modelo, Anio, Color, VIN) 
                    VALUES (@clienteID, @placa, @marca, @modelo, @anio, @color, @vin);
                    SELECT SCOPE_IDENTITY();";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@clienteID", cmbClientes.SelectedValue);
                cmd.Parameters.AddWithValue("@placa", txtPlaca.Text.Trim().ToUpper());
                cmd.Parameters.AddWithValue("@marca", txtMarca.Text.Trim());
                cmd.Parameters.AddWithValue("@modelo", txtModelo.Text.Trim());
                cmd.Parameters.AddWithValue("@anio", int.TryParse(txtAnio.Text, out int anio) ? anio : DateTime.Now.Year);
                cmd.Parameters.AddWithValue("@color", txtColor.Text.Trim());
                cmd.Parameters.AddWithValue("@vin", txtVin.Text.Trim().ToUpper());

                try
                {
                    // Capturamos el ID autogenerado por SQL Server
                    decimal idGenerado = Convert.ToDecimal(cmd.ExecuteScalar());
                    UltimoVehiculoIDCreado = Convert.ToInt32(idGenerado);

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al registrar el vehículo: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
