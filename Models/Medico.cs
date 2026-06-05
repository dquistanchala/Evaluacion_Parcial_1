using System;
using System.Collections.Generic;

namespace Clinica_Evaluacion.Models;

public partial class Medico
{
    public int MedicoId { get; set; }

    public string Nombre { get; set; } = null!;

    public string Especialidad { get; set; } = null!;

    public string? Telefono { get; set; }

    public string? Email { get; set; }

    public virtual ICollection<Consulta> Consulta { get; set; } = new List<Consulta>();
}
