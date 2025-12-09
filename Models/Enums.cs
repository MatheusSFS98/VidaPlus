namespace VidaPlus.Models
{
    public enum TipoUsuario
    {
        Paciente = 1,
        ProfissionalSaude = 2,
        Administrador = 3
    }

    public enum TipoAtendimento
    {
        Presencial = 1,
        Teleconsulta = 2
    }

    public enum StatusConsulta
    {
        Agendada = 1,
        Concluida = 2,
        Cancelada = 3
    }
}
