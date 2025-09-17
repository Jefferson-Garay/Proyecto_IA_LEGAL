using System;
using System.Collections.Generic;

namespace Proyecto_IA_LEGAL.CORE.Core.Entities;

public partial class EmbeddingClausula
{
    public long IdClausula { get; set; }

    public byte[] Vector { get; set; } = null!;

    public int Dimension { get; set; }

    public virtual Clausula IdClausulaNavigation { get; set; } = null!;
}
