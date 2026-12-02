using Microsoft.EntityFrameworkCore;
using TallerApi.Data;
using TallerApi.Dtos;
using TallerApi.Models;

namespace TallerApi.Services;

public interface IEstatusService : ICrudService<Estatus> { }
public class EstatusService(TallerDbContext db) : CrudService<Estatus>(db), IEstatusService { }

public interface IClienteService : ICrudService<Cliente> { }
public class ClienteService(TallerDbContext db) : CrudService<Cliente>(db), IClienteService { }

public interface IAutoService : ICrudService<Auto> { }
public class AutoService(TallerDbContext db) : CrudService<Auto>(db), IAutoService { }

public interface IEmpleadoService : ICrudService<Empleado> { }
public class EmpleadoService(TallerDbContext db) : CrudService<Empleado>(db), IEmpleadoService { }

public interface IServicioService : ICrudService<Servicio>
{
    Task<List<ServicioHoyDto>> GetHoyAsync(int? idCliente, int? idEmpleado, int? idEstatus);
    Task<List<ServicioHistorialDto>> GetHistorialAsync(int? idCliente, int? idEmpleado, DateOnly? fechaInicio, DateOnly? fechaFin);
    Task<(Servicio? Servicio, string? Error)> IngresarAsync(IngresoServicioDto dto);
}

public class ServicioService(TallerDbContext db) : CrudService<Servicio>(db), IServicioService
{
    private const int EstatusIngreso = 1;
    private const int EstatusListo = 4;

    // Opción 1: servicios que ingresaron HOY (cambiar el Where si "hoy" debe incluir autos aún en el taller)
    public async Task<List<ServicioHoyDto>> GetHoyAsync(int? idCliente, int? idEmpleado, int? idEstatus)
    {
        var hoy = DateOnly.FromDateTime(DateTime.Today);
        var q = Db.Servicios.AsNoTracking().Where(s => s.FechaIngreso == hoy);

        if (idCliente.HasValue)  q = q.Where(s => s.IdCliente  == idCliente);
        if (idEmpleado.HasValue) q = q.Where(s => s.IdEmpleado == idEmpleado);
        if (idEstatus.HasValue)  q = q.Where(s => s.IdEstatus  == idEstatus);

        return await q.OrderBy(s => s.IdEstatus).ThenBy(s => s.Id)
            .Select(s => new ServicioHoyDto(
                s.Id, s.Estatus!.Nombre, s.Cliente!.Nombre + " " + s.Cliente.Apellido,
                s.Cliente.Celular, s.Auto!.Marca, s.Auto.Placa))
            .ToListAsync();
    }

    // Opción 2: autos arreglados (estatus Listo) filtrados por fecha de salida
    public async Task<List<ServicioHistorialDto>> GetHistorialAsync(
        int? idCliente, int? idEmpleado, DateOnly? fechaInicio, DateOnly? fechaFin)
    {
        var q = Db.Servicios.AsNoTracking()
            .Where(s => s.IdEstatus == EstatusListo && s.FechaSalida != null);

        if (idCliente.HasValue)   q = q.Where(s => s.IdCliente  == idCliente);
        if (idEmpleado.HasValue)  q = q.Where(s => s.IdEmpleado == idEmpleado);
        if (fechaInicio.HasValue) q = q.Where(s => s.FechaSalida >= fechaInicio);
        if (fechaFin.HasValue)    q = q.Where(s => s.FechaSalida <= fechaFin);

        return await q.OrderByDescending(s => s.FechaSalida)
            .Select(s => new ServicioHistorialDto(
                s.Id, s.Cliente!.Nombre + " " + s.Cliente.Apellido, s.Cliente.Celular,
                s.Auto!.Marca, s.Auto.Placa, s.Empleado!.Nombre, s.Detalle, s.Kilometraje,
                s.FechaIngreso, s.FechaSalida))
            .ToListAsync();
    }

    // Opción 3: ingreso de un auto al taller (estatus inicial = Ingreso)
    public async Task<(Servicio?, string?)> IngresarAsync(IngresoServicioDto dto)
    {
        if (!await Db.Autos.AnyAsync(a => a.Id == dto.IdAuto))          return (null, "El auto no existe.");
        if (!await Db.Clientes.AnyAsync(c => c.Id == dto.IdCliente))    return (null, "El cliente no existe.");
        if (!await Db.Empleados.AnyAsync(e => e.Id == dto.IdEmpleado))  return (null, "El empleado no existe.");

        var servicio = new Servicio
        {
            IdAuto = dto.IdAuto, IdCliente = dto.IdCliente, IdEmpleado = dto.IdEmpleado,
            IdEstatus = EstatusIngreso, Detalle = dto.Detalle, Kilometraje = dto.Kilometraje,
            FechaIngreso = dto.FechaIngreso, FechaSalida = null
        };
        Db.Servicios.Add(servicio);
        await Db.SaveChangesAsync();
        return (servicio, null);
    }
}
