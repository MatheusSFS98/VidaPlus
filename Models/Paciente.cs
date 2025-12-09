using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace VidaPlus.Models
{
    public class Paciente
    {
        public int Id { get; set; }

        [Required]
        public int UsuarioId { get; set; }

        [Required, StringLength(14)]
        public string Cpf { get; set; }

        public DateTime DataNascimento { get; set; }

        [StringLength(20)]
        public string? Telefone { get; set; }

        // Navegação
        public Usuario? Usuario { get; set; }
        public Prontuario? Prontuario { get; set; }
        public ICollection<Consulta> Consultas { get; set; } = new List<Consulta>();
    }
}
