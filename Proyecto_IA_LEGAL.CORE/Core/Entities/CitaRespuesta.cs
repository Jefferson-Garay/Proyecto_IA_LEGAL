using System;
using System.Collections.Generic;

namespace Proyecto_IA_LEGAL.CORE.Core.Entities;

public partial class CitaRespuesta
{
    public long IdCita { get; set; }

    public long IdRespuesta { get; set; }

    public string TipoFuente { get; set; } = null!;

    public long IdFuente { get; set; }

    public double? Puntaje { get; set; }

    public virtual Respuesta IdRespuestaNavigation { get; set; } = null!;
}
