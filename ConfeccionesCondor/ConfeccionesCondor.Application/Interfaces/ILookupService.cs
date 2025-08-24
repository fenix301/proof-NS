using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using ConfeccionesCondor.Domain.Entities;

namespace ConfeccionesCondor.Application.Interfaces;
public interface ILookupService
{
    Task<List<TipoDocumento>> GetTiposDocumentoAsync();
    Task<List<Area>> GetAreasAsync();
}
