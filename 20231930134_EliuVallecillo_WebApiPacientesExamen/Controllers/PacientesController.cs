using _20231930134_EliuVallecillo_WebApiPacientesExamen.Domain;
using _20231930134_EliuVallecillo_WebApiPacientesExamen.Services.AppService;
using Microsoft.AspNetCore.Mvc;

namespace _20231930134_EliuVallecillo_WebApiPacientesExamen.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PacientesController : ControllerBase
    {
        private readonly IPacienteAppService _appService;

        public PacientesController(IPacienteAppService appService)
        {
            _appService = appService;
        }

        // GET api/pacientes
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var pacientes = await _appService.ObtenerTodosAsync();
            return Ok(pacientes);
        }

        // GET api/pacientes/1
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var paciente = await _appService.ObtenerPorIdAsync(id);
            if (paciente == null) return NotFound("Paciente no encontrado.");
            return Ok(paciente);
        }

        // POST api/pacientes
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Paciente paciente)
        {
            var (exito, mensaje, result) = await _appService.AgregarAsync(paciente);
            if (!exito) return BadRequest(mensaje);
            return CreatedAtAction(nameof(GetById), new { id = result!.Id }, result);
        }

        // PUT api/pacientes/1
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Paciente paciente)
        {
            if (id != paciente.Id) return BadRequest("El Id no coincide.");
            var (exito, mensaje, result) = await _appService.ActualizarAsync(paciente);
            if (!exito) return BadRequest(mensaje);
            return Ok(result);
        }

        // DELETE api/pacientes/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var (exito, mensaje) = await _appService.EliminarAsync(id);
            if (!exito) return NotFound(mensaje);
            return Ok(mensaje);
        }
    }
}
