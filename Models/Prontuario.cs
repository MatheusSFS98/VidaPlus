using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace VidaPlus.Models
{
    public class Prontuario
    {
        public int Id { get; set; }

        [Required]
        public int PacienteId { get; set; }

        public string? ObservacoesGerais { get; set; }

        // Navegação
        public Paciente? Paciente { get; set; }
        public ICollection<RegistroProntuario> Registros { get; set; } = new List<RegistroProntuario>();
    }
}
