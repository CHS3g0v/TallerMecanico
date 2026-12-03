using System.Data;
using Microsoft.Data.SqlClient;

namespace TallerMecanicoApp.Repositories;

internal sealed class ClientesRepository
{
    public DataTable Buscar(string filtro)
    {
        const string sql = """
            SELECT ClienteID AS [ID], Nombre AS [Nombre], Apellido AS [Apellido],
                   Telefono AS [Teléfono], Correo AS [Correo Electrónico], Direccion AS [Dirección]
            FROM dbo.Clientes
            WHERE Nombre LIKE @filtro OR Apellido LIKE @filtro OR Telefono LIKE @filtro
            """;

        using var conexion = DbConfig.CrearConexion();
        using var comando = new SqlCommand(sql, conexion);
        ComandosSql.AgregarFiltro(comando, filtro);
        conexion.Open();
        return ComandosSql.CargarTabla(comando);
    }

    public DataTable ObtenerParaSeleccion()
    {
        const string sql = """
            SELECT ClienteID, CONCAT_WS(N' ', Nombre, Apellido) AS NombreCompleto
            FROM dbo.Clientes
            ORDER BY Nombre, Apellido, ClienteID
            """;

        using var conexion = DbConfig.CrearConexion();
        using var comando = new SqlCommand(sql, conexion);
        conexion.Open();
        return ComandosSql.CargarTabla(comando);
    }

    public void Registrar(string nombre, string apellido, string telefono, string correo, string direccion)
    {
        const string sql = """
            INSERT INTO dbo.Clientes (Nombre, Apellido, Telefono, Correo, Direccion)
            VALUES (@nombre, @apellido, @telefono, @correo, @direccion)
            """;

        using var conexion = DbConfig.CrearConexion();
        using var comando = new SqlCommand(sql, conexion);
        ComandosSql.AgregarTexto(comando, "@nombre", 100, nombre);
        ComandosSql.AgregarTexto(comando, "@apellido", 100, apellido, requerido: false);
        ComandosSql.AgregarTexto(comando, "@telefono", 30, telefono);
        ComandosSql.AgregarTexto(comando, "@correo", 254, correo, requerido: false);
        ComandosSql.AgregarTexto(comando, "@direccion", 300, direccion, requerido: false);
        conexion.Open();
        comando.ExecuteNonQuery();
    }
}
