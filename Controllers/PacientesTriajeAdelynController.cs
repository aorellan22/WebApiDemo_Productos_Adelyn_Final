using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApiDemo.Modelo;

namespace WebApiDemo.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PacientesTriajeAdelynController : ControllerBase
    {
        private readonly AppDbContext _context;

        // Lista de médicos autorizados
        private static readonly string[] MedicosAutorizados =
        {
            "MED-1010",
            "MED-2020",
            "MED-3030",
            "MED-4040",
            "MED-5050"
        };

        public PacientesTriajeAdelynController(AppDbContext context)
        {
            _context = context;
        }

        // ======================================
        // POST – Crear paciente (SIN enviar ID)
        // ======================================
        [HttpPost]
        public async Task<ActionResult<PacientesTriajeAdelyn>> Post(
            [FromBody] PacientesTriajeAdelyn paciente)
        {
            // Validar médico
            if (!MedicosAutorizados.Contains(paciente.MedicoResponsable))
            {
                return Unauthorized("Médico no autorizado");
            }

            // Generar ID PAC-2026-XXX
            int correlativo = await _context.PacientesTriajeAdelyn.CountAsync() + 1;
            paciente.IdPaciente = $"PAC-2026-{correlativo:D3}";

            // Asignar valores del sistema
            paciente.Estado = "En espera";
            paciente.FechaIngreso = DateTime.Now;

            // Validación capacidad crítica
            if (paciente.NivelGravedad == 5)
            {
                int criticos = await _context.PacientesTriajeAdelyn
                    .CountAsync(p =>
                        p.NivelGravedad == 5 &&
                        p.Estado == "En espera");

                if (criticos >= 5)
                {
                    return BadRequest(
                        "Capacidad máxima alcanzada. Redirección inmediata a otro hospital sugerida."
                    );
                }
            }

            _context.PacientesTriajeAdelyn.Add(paciente);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = paciente.IdPaciente },
                paciente
            );
        }

        // ============================
        // GET por ID
        // ============================
        [HttpGet("{id}")]
        public async Task<ActionResult<PacientesTriajeAdelyn>> GetById(string id)
        {
            var paciente = await _context.PacientesTriajeAdelyn.FindAsync(id);

            if (paciente == null)
            {
                return NotFound();
            }

            return paciente;
        }

        // ============================
        // GET – Lista ordenada manualmente
        // ============================
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PacientesTriajeAdelyn>>> Get()
        {
            var lista = await _context.PacientesTriajeAdelyn.ToListAsync();

            // Ordenamiento manual (burbuja)
            for (int i = 0; i < lista.Count - 1; i++)
            {
                for (int j = 0; j < lista.Count - i - 1; j++)
                {
                    if (
                        lista[j].NivelGravedad < lista[j + 1].NivelGravedad ||
                        (lista[j].NivelGravedad == lista[j + 1].NivelGravedad &&
                         lista[j].FechaIngreso > lista[j + 1].FechaIngreso)
                    )
                    {
                        var temp = lista[j];
                        lista[j] = lista[j + 1];
                        lista[j + 1] = temp;
                    }
                }
            }

            return lista;
        }

        // ============================
        // PUT – Actualizar paciente
        // ============================
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(
            string id,
            [FromBody] PacientesTriajeAdelyn paciente)
        {
            if (id != paciente.IdPaciente)
            {
                return BadRequest("El ID no coincide");
            }

            var pacienteExistente = await _context.PacientesTriajeAdelyn.FindAsync(id);

            if (pacienteExistente == null)
            {
                return NotFound();
            }

            pacienteExistente.NivelGravedad = paciente.NivelGravedad;
            pacienteExistente.Estado = paciente.Estado;
            pacienteExistente.MedicoResponsable = paciente.MedicoResponsable;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // ============================
        // DELETE – Eliminar paciente
        // ============================
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var paciente = await _context.PacientesTriajeAdelyn.FindAsync(id);

            if (paciente == null)
            {
                return NotFound();
            }

            _context.PacientesTriajeAdelyn.Remove(paciente);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}