using System;
using System.Collections.Generic;

namespace Proyecto_IA_LEGAL.CORE.Core.Entities;

public partial class Ley
{
    public long IdLey { get; set; }

    public long IdJurisdiccion { get; set; }

    public string Codigo { get; set; } = null!;

    public string Titulo { get; set; } = null!;

    public string? Categoria { get; set; }

    public virtual ICollection<Articulo> Articulo { get; set; } = new List<Articulo>();

    public virtual Jurisdiccion IdJurisdiccionNavigation { get; set; } = null!;
}
