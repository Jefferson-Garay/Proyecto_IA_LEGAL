using System;
using System.Collections.Generic;

namespace Proyecto_IA_LEGAL.CORE.Core.Entities;

public partial class Respuesta
{
    public long IdRespuesta { get; set; }

    public long IdConsulta { get; set; }

    public string TextoRespuesta { get; set; } = null!;

    public DateTime FechaCreacion { get; set; }

    public bool TieneRiesgo { get; set; }

    public virtual ICollection<CitaRespuesta> CitaRespuesta { get; set; } = new List<CitaRespuesta>();

    public virtual Consulta IdConsultaNavigation { get; set; } = null!;
}
