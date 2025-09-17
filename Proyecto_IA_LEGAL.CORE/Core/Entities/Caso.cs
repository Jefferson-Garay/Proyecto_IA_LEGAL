using System;
using System.Collections.Generic;

namespace Proyecto_IA_LEGAL.CORE.Core.Entities;

public partial class Caso
{
    public long IdCaso { get; set; }

    public long IdCliente { get; set; }

    public long IdUsuarioResponsable { get; set; }

    public string Titulo { get; set; } = null!;

    public string? TipoAsunto { get; set; }

    public DateTime FechaApertura { get; set; }

    public string Estado { get; set; } = null!;

    public virtual ICollection<DocumentoCaso> DocumentoCaso { get; set; } = new List<DocumentoCaso>();

    public virtual Cliente IdClienteNavigation { get; set; } = null!;

    public virtual Usuario IdUsuarioResponsableNavigation { get; set; } = null!;

    public virtual ICollection<Recordatorio> Recordatorio { get; set; } = new List<Recordatorio>();
}
