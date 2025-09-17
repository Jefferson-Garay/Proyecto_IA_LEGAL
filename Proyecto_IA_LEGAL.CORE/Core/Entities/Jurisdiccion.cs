using System;
using System.Collections.Generic;

namespace Proyecto_IA_LEGAL.CORE.Core.Entities;

public partial class Jurisdiccion
{
    public long IdJurisdiccion { get; set; }

    public string CodigoPais { get; set; } = null!;

    public string? Region { get; set; }

    public string Nombre { get; set; } = null!;

    public virtual ICollection<Ley> Ley { get; set; } = new List<Ley>();

    public virtual ICollection<Plantilla> Plantilla { get; set; } = new List<Plantilla>();
}
