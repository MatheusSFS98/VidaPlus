using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace VidaPlus.Models
{
    public class Consulta
    {
        public int Id { get; set; }

        [Required]
        public int PacienteId { get; set; }

        [Required]
        public int ProfissionalId { get; set; }

        [Required]
        public int UnidadeId { get; set; }

        public DateTime DataHora { get; set; }

        [Required]
        public TipoAtendimento TipoAtendimento { get; set; }

        [Required]
        public StatusConsulta Status { get; set; }

        public string? Motivo { get; set; }

        // Navegação
        public Paciente? Paciente { get; set; }
        public ProfissionalSaude? Profissional { get; set; }
        public UnidadeSaude? UnidadeSaude { get; set; }

        public Teleconsulta? Teleconsulta { get; set; }
        public Prescricao? Prescricao { get; set; }
        public ICollection<RegistroProntuario> RegistrosProntuario { get; set; } = new List<RegistroProntuario>();
    }
}
