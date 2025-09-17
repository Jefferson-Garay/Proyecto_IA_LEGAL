using System;
using System.Collections.Generic;

namespace Proyecto_IA_LEGAL.CORE.Core.Entities;

public partial class Consentimiento
{
    public long IdConsentimiento { get; set; }

    public long IdCliente { get; set; }

    public long IdUsuario { get; set; }

    public string Alcance { get; set; } = null!;

    public DateTime FechaOtorgado { get; set; }

    public DateTime? FechaRevocado { get; set; }

    public virtual Cliente IdClienteNavigation { get; set; } = null!;

    public virtual Usuario IdUsuarioNavigation { get; set; } = null!;
}
