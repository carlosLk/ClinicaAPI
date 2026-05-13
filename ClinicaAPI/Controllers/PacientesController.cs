using Microsoft.AspNetCore.Mvc;
using ClinicaAPI.Data;
using ClinicaAPI.Models;

namespace ClinicaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")] // La ruta será: https://.../api/pacientes
    public class PacientesController : ControllerBase
    {
        private readonly ClinicaContext _context;

        public PacientesController(ClinicaContext context)
        {
            _context = context;
        }

        // GET: api/pacientes (Sirve para OBTENER todos los pacientes)
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(_context.Pacientes.ToList());
        }

        // POST: api/pacientes (Sirve para CREAR un nuevo paciente)
        [HttpPost]
        public IActionResult Post(Paciente paciente)
        {
            _context.Pacientes.Add(paciente);
            _context.SaveChanges();
            return Ok(paciente);
        }
    }
}