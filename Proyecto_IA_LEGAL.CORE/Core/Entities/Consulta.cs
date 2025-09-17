using System;
using System.Collections.Generic;

namespace Proyecto_IA_LEGAL.CORE.Core.Entities;

public partial class Consulta
{
    public long IdConsulta { get; set; }

    public long IdCliente { get; set; }

    public long IdUsuario { get; set; }

    public DateTime FechaConsulta { get; set; }

    public string TextoPregunta { get; set; } = null!;

    public virtual Cliente IdClienteNavigation { get; set; } = null!;

    public virtual Usuario IdUsuarioNavigation { get; set; } = null!;

    public virtual ICollection<Respuesta> Respuesta { get; set; } = new List<Respuesta>();
}
