namespace SistemaEventos.DTOs.EventoDto
{
    public class LerEventoDTO
    {
        public int EventoID { get; set; }
        public string Nome { get; set; } = null!;
        public DateOnly Data { get; set; }
        public string Local { get; set; } = null!;
        public List<string> Palestrantes { get; set; } = new List<string>();
        public List<int> PalestrantesIDs { get; set; } = new List<int>();
    }
}
