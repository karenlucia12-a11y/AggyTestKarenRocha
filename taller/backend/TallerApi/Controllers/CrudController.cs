using Microsoft.AspNetCore.Mvc;
using TallerApi.Models;
using TallerApi.Services;

namespace TallerApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public abstract class CrudController<T>(ICrudService<T> service) : ControllerBase where T : class, IEntity
{
    protected readonly ICrudService<T> Service = service;

    [HttpGet]
    public async Task<ActionResult<List<T>>> GetAll() => Ok(await Service.GetAllAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<T>> GetById(int id)
        => await Service.GetByIdAsync(id) is { } e ? Ok(e) : NotFound();

    [HttpPost]
    public async Task<ActionResult<T>> Create(T entity)
    {
        var created = await Service.CreateAsync(entity);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, T entity)
        => await Service.UpdateAsync(id, entity) ? NoContent() : NotFound();

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
        => await Service.DeleteAsync(id) ? NoContent() : NotFound();
}
