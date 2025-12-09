using System;

namespace VidaPlus.Models
{
    public class RegistroProntuario
    {
        public int Id { get; set; }
        public int ProntuarioId { get; set; }
        public int? ConsultaId { get; set; }
        public int ProfissionalId { get; set; }

        public DateTime DataRegistro { get; set; }
        public string Descricao { get; set; }

        // Navegação
        public Prontuario? Prontuario { get; set; }
        public Consulta? Consulta { get; set; }
        public ProfissionalSaude? Profissional { get; set; }
    }
}
