using System;
using System.Collections.Generic;

namespace Proyecto_IA_LEGAL.CORE.Core.Entities;

public partial class Clausula
{
    public long IdClausula { get; set; }

    public long IdVersion { get; set; }

    public int? NumeroClausula { get; set; }

    public int? NumeroPagina { get; set; }

    public string Texto { get; set; } = null!;

    public string? EtiquetaRiesgo { get; set; }

    public bool EsAmbiguo { get; set; }

    public virtual EmbeddingClausula? EmbeddingClausula { get; set; }

    public virtual VersionContrato IdVersionNavigation { get; set; } = null!;
}
