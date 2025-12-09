using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace VidaPlus.Models
{
    public class ProfissionalSaude
    {
        public int Id { get; set; }

        [Required]
        public int UsuarioId { get; set; }

        [Required, StringLength(80)]
        public string Especialidade { get; set; }

        [Required, StringLength(20)]
        public string RegistroConselho { get; set; }

        // Navegação
        public Usuario? Usuario { get; set; }
        public ICollection<Consulta> Consultas { get; set; } = new List<Consulta>();
        public ICollection<RegistroProntuario> Registros { get; set; } = new List<RegistroProntuario>();
        public ICollection<Prescricao> Prescricoes { get; set; } = new List<Prescricao>();
    }
}
