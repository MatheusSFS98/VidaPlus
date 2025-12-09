using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace VidaPlus.Models
{
    public class UnidadeSaude
    {
        public int Id { get; set; }

        [Required, StringLength(120)]
        public string Nome { get; set; }

        [StringLength(200)]
        public string? Endereco { get; set; }

        // Navegação
        public ICollection<Consulta> Consultas { get; set; } = new List<Consulta>();
    }
}
