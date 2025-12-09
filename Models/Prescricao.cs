using System.Collections.Generic;

namespace VidaPlus.Models
{
    public class Prescricao
    {
        public int Id { get; set; }
        public int ConsultaId { get; set; }
        public int ProfissionalId { get; set; }

        public string? Observacoes { get; set; }

        // Navegação
        public Consulta? Consulta { get; set; }
        public ProfissionalSaude? Profissional { get; set; }
        public ICollection<ItemPrescricao> Itens { get; set; } = new List<ItemPrescricao>();
    }
}
