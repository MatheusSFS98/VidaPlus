namespace VidaPlus.Models
{
    public class Teleconsulta
    {
        public int Id { get; set; }
        public int ConsultaId { get; set; }

        public string UrlSala { get; set; }
        public string TokenAcesso { get; set; }

        // Navegação
        public Consulta? Consulta { get; set; }
    }
}
