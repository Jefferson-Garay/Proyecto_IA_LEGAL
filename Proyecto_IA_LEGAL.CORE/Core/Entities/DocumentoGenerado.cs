using System;
using System.Collections.Generic;

namespace Proyecto_IA_LEGAL.CORE.Core.Entities;

public partial class DocumentoGenerado
{
    public long IdDocumento { get; set; }

    public long IdCliente { get; set; }

    public long IdUsuario { get; set; }

    public long IdPlantilla { get; set; }

    public DateTime FechaCreacion { get; set; }

    public string? RutaArchivo { get; set; }

    public string? RespuestasJson { get; set; }

    public virtual Cliente IdClienteNavigation { get; set; } = null!;

    public virtual Plantilla IdPlantillaNavigation { get; set; } = null!;

    public virtual Usuario IdUsuarioNavigation { get; set; } = null!;
}
