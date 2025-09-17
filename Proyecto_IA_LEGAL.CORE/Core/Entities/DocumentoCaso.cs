using System;
using System.Collections.Generic;

namespace Proyecto_IA_LEGAL.CORE.Core.Entities;

public partial class DocumentoCaso
{
    public long IdDocumentoCaso { get; set; }

    public long IdCaso { get; set; }

    public string TipoFuente { get; set; } = null!;

    public long IdFuente { get; set; }

    public virtual Caso IdCasoNavigation { get; set; } = null!;
}
