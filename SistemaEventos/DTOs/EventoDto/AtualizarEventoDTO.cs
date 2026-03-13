namespace SistemaEventos.DTOs.EventoDto
{
    public class AtualizarEventoDTO
    {
        public string Nome { get; set; } = null!;
        public DateOnly Data { get; set; }
        public string Local { get; set; } = null!;
    }
}
