using System;
using System.Collections.Generic;

namespace Proyecto_IA_LEGAL.CORE.Core.Entities;

public partial class EmbeddingArticulo
{
    public long IdVersionArticulo { get; set; }

    public byte[] Vector { get; set; } = null!;

    public int Dimension { get; set; }

    public virtual VersionArticulo IdVersionArticuloNavigation { get; set; } = null!;
}
