using _20231930134_EliuVallecillo_WebApiPacientesExamen.Domain;

namespace _20231930134_EliuVallecillo_WebApiPacientesExamen.Repositories
{
    public interface IPacienteRepository
    {
        Task<List<Paciente>> ObtenerTodosAsync();
        Task<Paciente?> ObtenerPorIdAsync(int id);
        Task<Paciente> AgregarAsync(Paciente paciente);
        Task<Paciente> ActualizarAsync(Paciente paciente);
        Task<bool> EliminarAsync(int id);
    }
}
