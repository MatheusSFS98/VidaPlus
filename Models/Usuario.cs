using System.ComponentModel.DataAnnotations;

namespace VidaPlus.Models
{
    public class Usuario
    {
        public int Id { get; set; }

        [Required, StringLength(120)]
        public string Nome { get; set; }

        [Required, StringLength(120)]
        public string Email { get; set; }

        [Required]
        public string SenhaHash { get; set; }

        [Required]
        public TipoUsuario TipoUsuario { get; set; }

        // Navegação
        public Paciente? Paciente { get; set; }
        public ProfissionalSaude? ProfissionalSaude { get; set; }
    }
}
