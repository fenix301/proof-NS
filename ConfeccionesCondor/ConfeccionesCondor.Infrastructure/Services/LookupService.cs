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
public class LookupService : ILookupService
{
    private readonly AppDbContext _db;
    public LookupService(AppDbContext db) => _db = db;

    public Task<List<TipoDocumento>> GetTiposDocumentoAsync() =>
        _db.TiposDocumento.AsNoTracking().OrderBy(x => x.Nombre).ToListAsync();

    public Task<List<Area>> GetAreasAsync() =>
        _db.Areas.AsNoTracking().OrderBy(x => x.Nombre).ToListAsync();
}