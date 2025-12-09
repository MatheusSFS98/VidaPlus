namespace VidaPlus.Models
{
    public class ItemPrescricao
    {
        public int Id { get; set; }
        public int PrescricaoId { get; set; }

        public string Medicamento { get; set; }
        public string Posologia { get; set; }

        // Navegação
        public Prescricao? Prescricao { get; set; }
    }
}
