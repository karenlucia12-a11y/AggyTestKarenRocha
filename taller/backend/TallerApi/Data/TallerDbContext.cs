using Microsoft.EntityFrameworkCore;
using TallerApi.Models;

namespace TallerApi.Data;

public class TallerDbContext(DbContextOptions<TallerDbContext> options) : DbContext(options)
{
    public DbSet<Estatus> Estatus => Set<Estatus>();
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Auto> Autos => Set<Auto>();
    public DbSet<Empleado> Empleados => Set<Empleado>();
    public DbSet<Servicio> Servicios => Set<Servicio>();
}
