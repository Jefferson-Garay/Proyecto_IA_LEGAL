using System;
using System.Collections.Generic;

namespace Proyecto_IA_LEGAL.CORE.Core.Entities;

public partial class Articulo
{
    public long IdArticulo { get; set; }

    public long IdLey { get; set; }

    public string Numero { get; set; } = null!;

    public string? Encabezado { get; set; }

    public virtual Ley IdLeyNavigation { get; set; } = null!;

    public virtual ICollection<VersionArticulo> VersionArticulo { get; set; } = new List<VersionArticulo>();
}
