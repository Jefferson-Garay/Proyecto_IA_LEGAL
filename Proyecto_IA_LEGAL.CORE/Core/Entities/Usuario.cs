using System;
using System.Collections.Generic;

namespace Proyecto_IA_LEGAL.CORE.Core.Entities;

public partial class Usuario
{
    public long IdUsuario { get; set; }

    public long IdCliente { get; set; }

    public string Correo { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public byte[] HashContrasena { get; set; } = null!;

    public DateTime FechaCreacion { get; set; }

    public bool Activo { get; set; }

    public virtual ICollection<Caso> Caso { get; set; } = new List<Caso>();

    public virtual ICollection<Consentimiento> Consentimiento { get; set; } = new List<Consentimiento>();

    public virtual ICollection<Consulta> Consulta { get; set; } = new List<Consulta>();

    public virtual ICollection<Contrato> Contrato { get; set; } = new List<Contrato>();

    public virtual ICollection<DocumentoGenerado> DocumentoGenerado { get; set; } = new List<DocumentoGenerado>();

    public virtual Cliente IdClienteNavigation { get; set; } = null!;

    public virtual ICollection<Rol> IdRol { get; set; } = new List<Rol>();
}
