using _20231930134_EliuVallecillo_WebApiPacientesExamen.Domain;

namespace _20231930134_EliuVallecillo_WebApiPacientesExamen.Services.AppService
{
    public interface IPacienteAppService
    {
        Task<List<Paciente>> ObtenerTodosAsync();
        Task<Paciente?> ObtenerPorIdAsync(int id);
        Task<(bool exito, string mensaje, Paciente? paciente)> AgregarAsync(Paciente paciente);
        Task<(bool exito, string mensaje, Paciente? paciente)> ActualizarAsync(Paciente paciente);
        Task<(bool exito, string mensaje)> EliminarAsync(int id);
    }
}
