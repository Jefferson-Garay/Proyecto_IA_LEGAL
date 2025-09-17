using System;
using System.Collections.Generic;

namespace Proyecto_IA_LEGAL.CORE.Core.Entities;

public partial class VersionArticulo
{
    public long IdVersionArticulo { get; set; }

    public long IdArticulo { get; set; }

    public int NumeroVersion { get; set; }

    public string Texto { get; set; } = null!;

    public string? UrlFuente { get; set; }

    public DateOnly VigenteDesde { get; set; }

    public DateOnly? VigenteHasta { get; set; }

    public bool EsActual { get; set; }

    public virtual EmbeddingArticulo? EmbeddingArticulo { get; set; }

    public virtual Articulo IdArticuloNavigation { get; set; } = null!;
}
