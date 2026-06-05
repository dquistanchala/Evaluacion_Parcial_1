using System;
using System.Collections.Generic;

namespace Clinica_Evaluacion.Models;

public partial class Paciente
{
    public int PacienteId { get; set; }

    public string Nombre { get; set; } = null!;

    public string Apellido { get; set; } = null!;

    public string? Direccion { get; set; }

    public string? Telefono { get; set; }

    public virtual ICollection<Consulta> Consulta { get; set; } = new List<Consulta>();
}
