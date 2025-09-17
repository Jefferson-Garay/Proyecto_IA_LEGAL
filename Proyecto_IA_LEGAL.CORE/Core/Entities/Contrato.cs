using System;
using System.Collections.Generic;

namespace Proyecto_IA_LEGAL.CORE.Core.Entities;

public partial class Contrato
{
    public long IdContrato { get; set; }

    public long IdCliente { get; set; }

    public string Titulo { get; set; } = null!;

    public long CreadoPor { get; set; }

    public DateTime FechaCreacion { get; set; }

    public virtual Usuario CreadoPorNavigation { get; set; } = null!;

    public virtual Cliente IdClienteNavigation { get; set; } = null!;

    public virtual ICollection<VersionContrato> VersionContrato { get; set; } = new List<VersionContrato>();
}
