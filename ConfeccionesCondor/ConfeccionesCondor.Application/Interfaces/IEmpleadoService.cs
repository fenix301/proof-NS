using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using ConfeccionesCondor.Domain.Entities;

namespace ConfeccionesCondor.Application.Interfaces;
public interface IEmpleadoService
{
    Task<List<Empleado>> GetAllAsync();
    Task<Empleado?> GetByIdAsync(int id);
    Task<Empleado> CreateAsync(Empleado e);
    Task UpdateAsync(Empleado e);
    Task DeleteAsync(int id);
}

