using System;
using System.Collections.Generic;

namespace Proyecto_IA_LEGAL.CORE.Core.Entities;

public partial class PreguntaPlantilla
{
    public long IdPregunta { get; set; }

    public long IdPlantilla { get; set; }

    public string Enunciado { get; set; } = null!;

    public string NombreVariable { get; set; } = null!;

    public string TipoDato { get; set; } = null!;

    public bool Requerido { get; set; }

    public virtual Plantilla IdPlantillaNavigation { get; set; } = null!;
}
