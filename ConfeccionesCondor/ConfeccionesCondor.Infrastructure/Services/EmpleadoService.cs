using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConfeccionesCondor.Application.Interfaces;
using ConfeccionesCondor.Domain.Entities;
using ConfeccionesCondor.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ConfeccionesCondor.Infrastructure.Services;
    public class EmpleadoService : IEmpleadoService
{
    private readonly AppDbContext _db;
    public EmpleadoService(AppDbContext db) => _db = db;

    public async Task<List<Empleado>> GetAllAsync() =>
        await _db.Empleados
            .Include(e => e.TipoDocumento)
            .Include(e => e.Area)
            .OrderBy(e => e.Nombres)
            .ToListAsync();

    public Task<Empleado?> GetByIdAsync(int id) =>
        _db.Empleados.Include(e => e.TipoDocumento).Include(e => e.Area)
            .FirstOrDefaultAsync(e => e.Id == id);

    public async Task<Empleado> CreateAsync(Empleado e)
    {
        _db.Empleados.Add(e);
        await _db.SaveChangesAsync();
        return e;
    }

    public async Task UpdateAsync(Empleado e)
    {
        _db.Empleados.Update(e);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await _db.Empleados.FindAsync(id);
        if (entity is null) return;
        _db.Empleados.Remove(entity);
        await _db.SaveChangesAsync();
    }
}