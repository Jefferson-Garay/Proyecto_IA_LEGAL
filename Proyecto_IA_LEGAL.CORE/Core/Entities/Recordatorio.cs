using System;
using System.Collections.Generic;

namespace Proyecto_IA_LEGAL.CORE.Core.Entities;

public partial class Recordatorio
{
    public long IdRecordatorio { get; set; }

    public long IdCaso { get; set; }

    public DateTime FechaVencimiento { get; set; }

    public string Descripcion { get; set; } = null!;

    public DateTime? FechaEnviado { get; set; }

    public virtual Caso IdCasoNavigation { get; set; } = null!;
}
