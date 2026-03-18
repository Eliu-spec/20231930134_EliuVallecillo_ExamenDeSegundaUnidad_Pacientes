using _20231930134_EliuVallecillo_WebApiPacientesExamen.Domain;
using _20231930134_EliuVallecillo_WebApiPacientesExamen.Repositories;
using _20231930134_EliuVallecillo_WebApiPacientesExamen.Services.DomainService;

namespace _20231930134_EliuVallecillo_WebApiPacientesExamen.Services.AppService
{
    public class PacienteAppService : IPacienteAppService
    {
        private readonly IPacienteRepository _repository;
        private readonly PacienteDomainService _domainService;

        public PacienteAppService(IPacienteRepository repository, PacienteDomainService domainService)
        {
            _repository = repository;
            _domainService = domainService;
        }

        public async Task<List<Paciente>> ObtenerTodosAsync()
            => await _repository.ObtenerTodosAsync();

        public async Task<Paciente?> ObtenerPorIdAsync(int id)
            => await _repository.ObtenerPorIdAsync(id);

        public async Task<(bool exito, string mensaje, Paciente? paciente)> AgregarAsync(Paciente paciente)
        {
            var (esValido, mensaje) = _domainService.Validar(paciente);
            if (!esValido) return (false, mensaje, null);

            var result = await _repository.AgregarAsync(paciente);
            return (true, "Paciente agregado correctamente.", result);
        }

        public async Task<(bool exito, string mensaje, Paciente? paciente)> ActualizarAsync(Paciente paciente)
        {
            var existente = await _repository.ObtenerPorIdAsync(paciente.Id);
            if (existente == null) return (false, "Paciente no encontrado.", null);

            var (esValido, mensaje) = _domainService.Validar(paciente);
            if (!esValido) return (false, mensaje, null);

            var result = await _repository.ActualizarAsync(paciente);
            return (true, "Paciente actualizado correctamente.", result);
        }

        public async Task<(bool exito, string mensaje)> EliminarAsync(int id)
        {
            var eliminado = await _repository.EliminarAsync(id);
            if (!eliminado) return (false, "Paciente no encontrado.");
            return (true, "Paciente inactivado correctamente.");
        }
    }
}
