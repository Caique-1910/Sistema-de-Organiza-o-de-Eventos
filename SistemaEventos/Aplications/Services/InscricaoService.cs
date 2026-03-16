using SistemaEventos.Domains;
using SistemaEventos.DTOs.InscricaoDto;
using SistemaEventos.Exceptions;
using SistemaEventos.Interfaces;

namespace SistemaEventos.Aplications.Services
{
    public class InscricaoService
    {
        private readonly IInscricaoRepository _repository;

        public InscricaoService(IInscricaoRepository repository)
        {
            _repository = repository;
        }

        private static LerInscricaoDTO LerDTO(Inscricao inscricaoDto)
        {
            LerInscricaoDTO lerInscricao = new LerInscricaoDTO
            {
            };

            return lerInscricao;
        }


        public List<Inscricao> Listar()
        {
            List<Inscricao> inscricoes = _repository.Listar();
            List<LerInscricaoDTO> inscricaoDto = inscricoes.Select(Db => LerDTO(Db)).ToList();
            return inscricoes;
        }

        public LerInscricaoDTO ObterPorId(int id)
        {
            Inscricao inscricao = _repository.ObterPorId(id);

            if (inscricao == null)
            {
                throw new DomainException("Palestrante não encontrado.");
            }

            return LerDTO(inscricao);
        }

        public LerInscricaoDTO Adicionar(CriarInscricaoDTO inscricaoDto)
        {
            Inscricao inscricao = new Inscricao
            {
                IdEvento = inscricaoDto.IdEvento,
                IdParticipante = inscricaoDto.IdParticipante
            };

            _repository.Adicionar(inscricao);
            return LerDTO(inscricao);
        }

        public LerInscricaoDTO Deletar(int id)
        {
           Inscricao inscricao = _repository.ObterPorId(id);

            if (inscricao == null)
            {
                throw new DomainException("Usuário não encontrado");
            }

            _repository.Deletar(id);
            return LerDTO(inscricao);
        }
    }
}
