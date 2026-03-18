namespace _20231930134_EliuVallecillo_WebApiPacientesExamen.Domain
{
    public class Paciente
    {
       public int Id { get; set; }
       public string NombreCompleto { get; set; } = string.Empty;
       public string NumeroIdentidad { get; set; } = string.Empty;
       public DateTime FechaNacimiento { get; set; }
       public string Telefono { get; set; } = string.Empty;
       public bool Activo { get; set; } = true;
    }
}
