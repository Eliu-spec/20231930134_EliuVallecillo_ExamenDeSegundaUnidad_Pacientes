using _20231930134_EliuVallecillo_WebApiPacientesExamen.Domain;

namespace _20231930134_EliuVallecillo_WebApiPacientesExamen.Services.DomainService
{
    public class PacienteDomainService
    {
        public (bool esValido, string mensaje) Validar(Paciente paciente)
        {
            if (string.IsNullOrWhiteSpace(paciente.NombreCompleto))
                return (false, "El nombre completo no puede estar vacío.");

            if (string.IsNullOrWhiteSpace(paciente.NumeroIdentidad) || paciente.NumeroIdentidad.Length != 13)
                return (false, "La identidad no puede estar vacía y debe tener exactamente 13 caracteres.");

            if (string.IsNullOrWhiteSpace(paciente.Telefono) || paciente.Telefono.Length < 8)
                return (false, "El teléfono no puede estar vacío y debe tener al menos 8 dígitos.");

            if (paciente.FechaNacimiento > DateTime.Now)
                return (false, "La fecha de nacimiento no puede ser mayor a la fecha actual.");

            return (true, string.Empty);
        }
    }
}
