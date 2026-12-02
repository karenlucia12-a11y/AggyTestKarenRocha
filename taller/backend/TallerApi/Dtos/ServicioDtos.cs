using System.ComponentModel.DataAnnotations;

namespace TallerApi.Dtos;

// Opción 1: autos del día
public record ServicioHoyDto(int Id, string Estatus, string Cliente, string CelularCliente,
                             string AutoMarca, string AutoPlaca);

// Opción 2: historial
public record ServicioHistorialDto(int Id, string Cliente, string CelularCliente, string AutoMarca,
                                   string AutoPlaca, string Empleado, string Detalle, int Kilometraje,
                                   DateOnly FechaIngreso, DateOnly? FechaSalida);

// Opción 3: ingreso al taller
public class IngresoServicioDto
{
    [Range(1, int.MaxValue)] public int IdAuto { get; set; }
    [Range(1, int.MaxValue)] public int IdCliente { get; set; }
    [Range(1, int.MaxValue)] public int IdEmpleado { get; set; }
    [Required, MaxLength(500)] public string Detalle { get; set; } = "";
    [Range(0, int.MaxValue)] public int Kilometraje { get; set; }
    public DateOnly FechaIngreso { get; set; }
}
