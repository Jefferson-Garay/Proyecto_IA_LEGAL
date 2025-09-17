using System;
using System.Collections.Generic;

namespace Proyecto_IA_LEGAL.CORE.Core.Entities;

public partial class Cliente
{
    public long IdCliente { get; set; }

    public string Nombre { get; set; } = null!;

    public DateTime FechaCreacion { get; set; }

    public virtual ICollection<Caso> Caso { get; set; } = new List<Caso>();

    public virtual ICollection<Consentimiento> Consentimiento { get; set; } = new List<Consentimiento>();

    public virtual ICollection<Consulta> Consulta { get; set; } = new List<Consulta>();

    public virtual ICollection<Contrato> Contrato { get; set; } = new List<Contrato>();

    public virtual ICollection<DocumentoGenerado> DocumentoGenerado { get; set; } = new List<DocumentoGenerado>();

    public virtual ICollection<Usuario> Usuario { get; set; } = new List<Usuario>();
}
