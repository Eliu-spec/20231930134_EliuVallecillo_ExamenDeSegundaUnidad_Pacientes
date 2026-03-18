using Microsoft.EntityFrameworkCore;
using _20231930134_EliuVallecillo_WebApiPacientesExamen.Databases;
using _20231930134_EliuVallecillo_WebApiPacientesExamen.Domain;

namespace _20231930134_EliuVallecillo_WebApiPacientesExamen.Repositories
{
    public class PacienteRepository : IPacienteRepository
    {
        private readonly AppDbContext _context;

        public PacienteRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Paciente>> ObtenerTodosAsync()
        {
            return await _context.Pacientes.ToListAsync();
        }

        public async Task<Paciente?> ObtenerPorIdAsync(int id)
        {
            return await _context.Pacientes.FindAsync(id);
        }

        public async Task<Paciente> AgregarAsync(Paciente paciente)
        {
            _context.Pacientes.Add(paciente);
            await _context.SaveChangesAsync();
            return paciente;
        }

        public async Task<Paciente> ActualizarAsync(Paciente paciente)
        {
            var existente = await _context.Pacientes.FindAsync(paciente.Id);
            if (existente == null) throw new Exception("Paciente no encontrado.");

            existente.NombreCompleto = paciente.NombreCompleto;
            existente.NumeroIdentidad = paciente.NumeroIdentidad;
            existente.FechaNacimiento = paciente.FechaNacimiento;
            existente.Telefono = paciente.Telefono;
            existente.Activo = paciente.Activo;

            await _context.SaveChangesAsync();
            return existente;
        }

        public async Task<bool> EliminarAsync(int id)
        {
            var paciente = await _context.Pacientes.FindAsync(id);
            if (paciente == null) return false;

            // Inactivar en lugar de borrar físicamente
            paciente.Activo = false;
            _context.Pacientes.Update(paciente);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
