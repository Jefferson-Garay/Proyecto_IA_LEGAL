using System;
using System.Collections.Generic;

namespace Proyecto_IA_LEGAL.CORE.Core.Entities;

public partial class VersionContrato
{
    public long IdVersion { get; set; }

    public long IdContrato { get; set; }

    public int NumeroVersion { get; set; }

    public string RutaArchivo { get; set; } = null!;

    public byte[]? HashArchivo { get; set; }

    public bool EsActual { get; set; }

    public DateTime FechaSubida { get; set; }

    public virtual ICollection<Clausula> Clausula { get; set; } = new List<Clausula>();

    public virtual Contrato IdContratoNavigation { get; set; } = null!;
}
