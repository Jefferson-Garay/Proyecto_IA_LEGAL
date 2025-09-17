using System;
using System.Collections.Generic;

namespace Proyecto_IA_LEGAL.CORE.Core.Entities;

public partial class Plantilla
{
    public long IdPlantilla { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Categoria { get; set; }

    public long? IdJurisdiccion { get; set; }

    public int NumeroVersion { get; set; }

    public string Cuerpo { get; set; } = null!;

    public bool Activa { get; set; }

    public virtual ICollection<DocumentoGenerado> DocumentoGenerado { get; set; } = new List<DocumentoGenerado>();

    public virtual Jurisdiccion? IdJurisdiccionNavigation { get; set; }

    public virtual ICollection<PreguntaPlantilla> PreguntaPlantilla { get; set; } = new List<PreguntaPlantilla>();
}
