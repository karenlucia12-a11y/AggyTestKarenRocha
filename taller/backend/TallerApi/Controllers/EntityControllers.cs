using Microsoft.AspNetCore.Mvc;
using TallerApi.Dtos;
using TallerApi.Models;
using TallerApi.Services;

namespace TallerApi.Controllers;

public class EstatusController(IEstatusService s) : CrudController<Estatus>(s) { }
public class ClienteController(IClienteService s) : CrudController<Cliente>(s) { }
public class AutoController(IAutoService s) : CrudController<Auto>(s) { }
public class EmpleadoController(IEmpleadoService s) : CrudController<Empleado>(s) { }

public class ServicioController(IServicioService servicios) : CrudController<Servicio>(servicios)
{
    // GET api/servicio/hoy?idCliente=1&idEmpleado=3&idEstatus=2
    [HttpGet("hoy")]
    public async Task<ActionResult<List<ServicioHoyDto>>> Hoy(int? idCliente, int? idEmpleado, int? idEstatus)
        => Ok(await servicios.GetHoyAsync(idCliente, idEmpleado, idEstatus));

    // GET api/servicio/historial?idCliente=1&idEmpleado=3&fechaInicio=2026-11-01&fechaFin=2026-12-02
    [HttpGet("historial")]
    public async Task<ActionResult<List<ServicioHistorialDto>>> Historial(
        int? idCliente, int? idEmpleado, DateOnly? fechaInicio, DateOnly? fechaFin)
    {
        if (fechaInicio > fechaFin) return BadRequest("fechaInicio no puede ser mayor que fechaFin.");
        return Ok(await servicios.GetHistorialAsync(idCliente, idEmpleado, fechaInicio, fechaFin));
    }

    // POST api/servicio/ingreso
    [HttpPost("ingreso")]
    public async Task<ActionResult<Servicio>> Ingreso(IngresoServicioDto dto)
    {
        var (servicio, error) = await servicios.IngresarAsync(dto);
        if (error is not null) return BadRequest(error);
        return CreatedAtAction(nameof(GetById), new { id = servicio!.Id }, servicio);
    }
}
