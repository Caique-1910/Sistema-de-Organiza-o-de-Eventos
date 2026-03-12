using SistemaEventos.Domains;
using SistemaEventos.DTOs.EventoDto;

namespace SistemaEventos.Aplications.Conversoes
{
    public class EventoParaDTO
    {
        public static LerEventoDTO ConverterParaDto(Evento evento)
        {
            return new LerEventoDTO
            {
                EventoID = evento.EventoID,
                Nome = evento.Nome,
                Data = evento.Data,
                Local = evento.Local,
                PalestranteID = evento.PalestrantesIDs.Select(p => p.PalestranteID).ToList(),
                Palestrantes = evento.Palestrantes.Select(p => p.Nome).ToList()
            };
        }
    }
}
