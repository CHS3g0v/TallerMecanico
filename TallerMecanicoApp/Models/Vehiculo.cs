namespace TallerMecanicoApp.Models;

public sealed class Vehiculo
{
    public Vehiculo(int vehiculoId, int clienteId, string placa, string marca, string? modelo, int anio,
        string? color = null, string? vin = null)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(vehiculoId);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(clienteId);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(anio);
        ArgumentException.ThrowIfNullOrWhiteSpace(placa);
        ArgumentException.ThrowIfNullOrWhiteSpace(marca);

        VehiculoId = vehiculoId;
        ClienteId = clienteId;
        Placa = placa.Trim().ToUpperInvariant();
        Marca = marca.Trim();
        Modelo = string.IsNullOrWhiteSpace(modelo) ? null : modelo.Trim();
        Anio = anio;
        Color = string.IsNullOrWhiteSpace(color) ? null : color.Trim();
        Vin = string.IsNullOrWhiteSpace(vin) ? null : vin.Trim().ToUpperInvariant();
    }

    public int VehiculoId { get; }
    public int ClienteId { get; }
    public string Placa { get; }
    public string Marca { get; }
    public string? Modelo { get; }
    public int Anio { get; }
    public string? Color { get; }
    public string? Vin { get; }

    public string Descripcion => $"{Placa} - {Marca} {Modelo} ({Anio})";
}
