using System.Data;
using Microsoft.Data.SqlClient;

namespace TallerMecanicoApp.Repositories;

internal sealed record RefaccionDisponible(int Id, string Codigo, string Nombre, int Stock, decimal PrecioVenta)
{
    public string Etiqueta => $"{Codigo} · {Nombre} ({Stock:N0} disponibles)";
}

internal sealed class InventarioRepository
{
    public DataTable Buscar(string filtro)
    {
        const string sql = """
            SELECT RefaccionID AS [ID], CodigoRefaccion AS [Código SKU],
                   Nombre AS [Descripción de la Pieza], StockActual AS [Stock Actual],
                   PrecioCompra AS [Precio Compra], PrecioVenta AS [Precio Venta],
                   Ubicacion AS [Ubicación en Almacén]
            FROM dbo.Inventario
            WHERE Nombre LIKE @filtro OR CodigoRefaccion LIKE @filtro OR Ubicacion LIKE @filtro
            ORDER BY Nombre, RefaccionID;
            """;

        using var conexion = DbConfig.CrearConexion();
        using var comando = new SqlCommand(sql, conexion);
        ComandosSql.AgregarFiltro(comando, filtro);
        conexion.Open();
        return ComandosSql.CargarTabla(comando);
    }

    public List<RefaccionDisponible> ObtenerDisponibles()
    {
        const string sql = """
            SELECT RefaccionID, CodigoRefaccion, Nombre, StockActual, PrecioVenta
            FROM dbo.Inventario
            WHERE StockActual > 0
            ORDER BY Nombre, RefaccionID;
            """;

        using var conexion = DbConfig.CrearConexion();
        using var comando = new SqlCommand(sql, conexion);
        conexion.Open();
        using var lector = comando.ExecuteReader();
        var refacciones = new List<RefaccionDisponible>();
        while (lector.Read())
        {
            refacciones.Add(new RefaccionDisponible(lector.GetInt32(0), lector.GetString(1), lector.GetString(2),
                lector.GetInt32(3), lector.GetDecimal(4)));
        }

        return refacciones;
    }

    public void Registrar(string codigo, string nombre, int stock, decimal compra, decimal venta, string ubicacion)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(stock);
        const string sql = """
            INSERT INTO dbo.Inventario (CodigoRefaccion, Nombre, StockActual, PrecioCompra, PrecioVenta, Ubicacion)
            VALUES (@codigo, @nombre, @stock, @compra, @venta, @ubicacion);
            """;

        using var conexion = DbConfig.CrearConexion();
        using var comando = new SqlCommand(sql, conexion);
        ComandosSql.AgregarTexto(comando, "@codigo", 50, codigo.ToUpperInvariant());
        ComandosSql.AgregarTexto(comando, "@nombre", 160, nombre);
        ComandosSql.AgregarTexto(comando, "@ubicacion", 120, ubicacion, requerido: false);
        comando.Parameters.Add("@stock", SqlDbType.Int).Value = stock;
        ComandosSql.AgregarImporte(comando, "@compra", compra);
        ComandosSql.AgregarImporte(comando, "@venta", venta);
        conexion.Open();
        comando.ExecuteNonQuery();
    }

    internal static void DescontarStock(SqlConnection conexion, SqlTransaction transaccion,
        int refaccionId, int cantidad)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(cantidad);
        const string sql = """
            UPDATE dbo.Inventario SET StockActual = StockActual - @cantidad
            WHERE RefaccionID = @refaccionId AND StockActual >= @cantidad;
            """;

        using var comando = new SqlCommand(sql, conexion, transaccion);
        comando.Parameters.Add("@refaccionId", SqlDbType.Int).Value = refaccionId;
        comando.Parameters.Add("@cantidad", SqlDbType.Int).Value = cantidad;
        if (comando.ExecuteNonQuery() != 1)
        {
            throw new InvalidOperationException("Stock insuficiente o refacción no disponible. El inventario no se modificó.");
        }
    }
}
