using SistemaEventos.Aplications.Conversoes;
using SistemaEventos.Domains;
using SistemaEventos.DTOs.EventoDto;
using SistemaEventos.Exceptions;
using SistemaEventos.Interfaces;

namespace SistemaEventos.Aplications.Services
{
    public class EventoService
    {
        private readonly IEventoRepository _repository;

        public EventoService(IEventoRepository repository)
        {
            _repository = repository;
        }

        public List<Evento> Listar()
        {
            List<Evento> eventos = _repository.Listar();

            List<LerEventoDTO> eventosDTO = eventos.Select(EventoParaDTO.ConverterParaDto).ToList();

            return eventosDTO;
        }

        public LerEventoDTO ObterPorId(int id)
        {
            Evento evento = _repository.ObterPorId(id);

            if (evento == null)
            {
                throw new DomainException("Evento não encontrado.");
            }

            return EventoParaDTO.ConverterParaDto(evento);
        }

        public static void ValidarCadastro(CriarEventoDTO eventoDTO)
        {
            if (string.IsNullOrWhiteSpace(eventoDTO.Nome))
            {
                throw new DomainException("O nome do evento é obrigatório.");
            }
            if (eventoDTO.Data == default)
            {
                throw new DomainException("A data do evento é obrigatória.");
            }
            if (string.IsNullOrWhiteSpace(eventoDTO.Local))
            {
                throw new DomainException("O local do evento é obrigatório.");
            }
        }

        public LerEventoDTO Adicionar(CriarEventoDTO eventoDTO)
        {
            ValidarCadastro(eventoDTO);
            if (_repository.EventoExiste(eventoDTO.Nome))
            {
                throw new DomainException("Já existe um evento com esse nome.");
            }
            Evento evento = new Evento
            {
                Nome = eventoDTO.Nome,
                Data = eventoDTO.Data,
                Local = eventoDTO.Local
            };
            _repository.Adicionar(evento, eventoDTO.PalestrantesIds);
            return EventoParaDTO.ConverterParaDto(evento);
        }

        public LerEventoDTO Atualizar(int id, AtualizarEventoDTO atualizarEventoDTO)
        {
            Evento evento = _repository.ObterPorId(id);

            if (evento == null)
            {
                throw new DomainException("Evento não encontrado.");
            }

            if (!string.IsNullOrWhiteSpace(atualizarEventoDTO.Nome))
            {
                evento.Nome = atualizarEventoDTO.Nome;
            }

            if (atualizarEventoDTO.Data != default)
            {
                evento.Data = atualizarEventoDTO.Data;
            }

            if (!string.IsNullOrWhiteSpace(atualizarEventoDTO.Local))
            {
                evento.Local = atualizarEventoDTO.Local;
            }

            _repository.Atualizar(evento, atualizarEventoDTO.PalestrantesIds);
            return EventoParaDTO.ConverterParaDto(evento);
        }

        public void Deletar(int id)
        {
            Evento evento = _repository.ObterPorId(id);

            if (evento == null)
            {
                throw new DomainException("Evento não encontrado.");
            }

           _repository.Deletar(id);
        }
    }
}
