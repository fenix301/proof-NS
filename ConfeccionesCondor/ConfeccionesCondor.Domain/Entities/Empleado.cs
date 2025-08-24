using ConfeccionesCondor.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConfeccionesCondor.Domain.Entities;
public class Empleado
{
    public int Id { get; set; }

    public int TipoDocumentoId { get; set; }
    public string NumeroDocumento { get; set; } = string.Empty;

    public string Nombres { get; set; } = string.Empty;
    public string Apellidos { get; set; } = string.Empty;
    public DateTime FechaNacimiento { get; set; }

    public int AreaId { get; set; }

    public TipoDocumento? TipoDocumento { get; set; }
    public Area? Area { get; set; }
}

