namespace SistemaEventos.DTOs.PalestranteDto
{
    public class LerPalestranteDTO
    {
        public int PalestranteID { get; set; }
        public string Nome { get; set; } = null!;
        public string Especialidade { get; set; } = null!;
        public List<string> Eventos { get; set; } = new List<string>();
    }
}
