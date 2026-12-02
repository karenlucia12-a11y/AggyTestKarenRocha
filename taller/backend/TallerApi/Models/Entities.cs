using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace TallerApi.Models;

public interface IEntity { int Id { get; set; } }

[Table("estatus")]
public class Estatus : IEntity
{
    public int Id { get; set; }
    [Required, MaxLength(30)] public string Nombre { get; set; } = "";
}

[Table("cliente")]
public class Cliente : IEntity
{
    public int Id { get; set; }
    [Required, MaxLength(60)] public string Nombre { get; set; } = "";
    [Required, MaxLength(60)] public string Apellido { get; set; } = "";
    [Required, MaxLength(20)] public string Celular { get; set; } = "";
}

[Table("auto")]
public class Auto : IEntity
{
    public int Id { get; set; }
    [Required, MaxLength(50)] public string Marca { get; set; } = "";
    [Required, MaxLength(15)] public string Placa { get; set; } = "";
}

[Table("empleado")]
public class Empleado : IEntity
{
    public int Id { get; set; }
    [Required, MaxLength(100)] public string Nombre { get; set; } = "";
    [Range(1, 2)] public short TipoEmpleado { get; set; } // 1 Gerente, 2 Empleado
    [Required, MaxLength(20)] public string Celular { get; set; } = "";
}

[Table("servicio")]
public class Servicio : IEntity
{
    public int Id { get; set; }
    public int IdAuto { get; set; }
    public int IdCliente { get; set; }
    public int IdEmpleado { get; set; }
    public int IdEstatus { get; set; }
    [Required, MaxLength(500)] public string Detalle { get; set; } = "";
    [Range(0, int.MaxValue)] public int Kilometraje { get; set; }
    public DateOnly FechaIngreso { get; set; }
    public DateOnly? FechaSalida { get; set; }

    [JsonIgnore] public Auto? Auto { get; set; }
    [JsonIgnore] public Cliente? Cliente { get; set; }
    [JsonIgnore] public Empleado? Empleado { get; set; }
    [JsonIgnore] public Estatus? Estatus { get; set; }
}
