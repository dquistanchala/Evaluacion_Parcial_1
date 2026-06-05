using System;
using System.Collections.Generic;

namespace Clinica_Evaluacion.Models;

public partial class Consulta
{
    public int ConsultaId { get; set; }

    public int PacienteId { get; set; }

    public int MedicoId { get; set; }

    public DateOnly Fecha { get; set; }

    public string? Diagnostico { get; set; }

    public string? Tratamiento { get; set; }

    public virtual Medico Medico { get; set; } = null!;

    public virtual Paciente Paciente { get; set; } = null!;
}
