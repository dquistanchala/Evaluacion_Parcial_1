using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Clinica_Evaluacion.Models;
using Clinica_Evaluacion.Data;

namespace Clinica_Evaluacion.Controllers
{
    public class ConsultasController : Controller
    {
        private readonly ClinicaDbContext _context;

        public ConsultasController(ClinicaDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var consultas = _context.Consultas
                .Include(c => c.Paciente)
                .Include(c => c.Medico);
            return View(await consultas.ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var consulta = await _context.Consultas
                .Include(c => c.Paciente)
                .Include(c => c.Medico)
                .FirstOrDefaultAsync(m => m.ConsultaId == id);

            if (consulta == null) return NotFound();

            return View(consulta);
        }

        public IActionResult Create()
        {
            ViewData["PacienteId"] = new SelectList(_context.Pacientes, "PacienteId", "Nombre");
            ViewData["MedicoId"] = new SelectList(_context.Medicos, "MedicoId", "Nombre");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ConsultaId,PacienteId,MedicoId,Fecha,Diagnostico,Tratamiento")] Consulta consulta)
        {
            ModelState.Remove("Medico");
            ModelState.Remove("Paciente");

            if (ModelState.IsValid)
            {
                _context.Add(consulta);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["PacienteId"] = new SelectList(_context.Pacientes, "PacienteId", "Nombre", consulta.PacienteId);
            ViewData["MedicoId"] = new SelectList(_context.Medicos, "MedicoId", "Nombre", consulta.MedicoId);
            return View(consulta);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var consulta = await _context.Consultas.FindAsync(id);

            if (consulta == null) return NotFound();

            ViewData["PacienteId"] = new SelectList(_context.Pacientes, "PacienteId", "Nombre", consulta.PacienteId);
            ViewData["MedicoId"] = new SelectList(_context.Medicos, "MedicoId", "Nombre", consulta.MedicoId);
            return View(consulta);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ConsultaId,PacienteId,MedicoId,Fecha,Diagnostico,Tratamiento")] Consulta consulta)
        {
            if (id != consulta.ConsultaId) return NotFound();

            ModelState.Remove("Medico");
            ModelState.Remove("Paciente");

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(consulta);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Consultas.Any(e => e.ConsultaId == consulta.ConsultaId))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["PacienteId"] = new SelectList(_context.Pacientes, "PacienteId", "Nombre", consulta.PacienteId);
            ViewData["MedicoId"] = new SelectList(_context.Medicos, "MedicoId", "Nombre", consulta.MedicoId);
            return View(consulta);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var consulta = await _context.Consultas
                .Include(c => c.Paciente)
                .Include(c => c.Medico)
                .FirstOrDefaultAsync(m => m.ConsultaId == id);

            if (consulta == null) return NotFound();

            return View(consulta);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var consulta = await _context.Consultas.FindAsync(id);
            if (consulta != null)
            {
                _context.Consultas.Remove(consulta);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}