using SistemaEventos.Domains;
using SistemaEventos.DTOs.PalestranteDto;
using SistemaEventos.DTOs.ParticipanteDto;
using SistemaEventos.Exceptions;
using SistemaEventos.Interfaces;

namespace SistemaEventos.Aplications.Services
{
    public class ParticipanteService
    {
        private readonly IParticipanteRepository _repository;

        public ParticipanteService(IParticipanteRepository repository)
        {
            _repository = repository;
        }

        private static LerParticipanteDTO LerDTO(Participante participante)
        {
            LerParticipanteDTO lerParticipante = new LerParticipanteDTO
            {
                ParticipanteID = participante.ParticipanteID,
                Nome = participante.Nome,
                Email = participante.Email
                
            };

            return lerParticipante;
        }


        public List<LerParticipanteDTO> Listar()
        {
            List<Participante> participantes = _repository.Listar();
            List<LerParticipanteDTO> particiapanteDto = participantes.Select(pDb => LerDTO(pDb)).ToList();
            return particiapanteDto;
        }

        public LerParticipanteDTO ObterPorId(int id)
        {
            Participante participante = _repository.ObterPorId(id);

            if (participante == null)
            {
                throw new DomainException("Palestrante não encontrado.");
            }

            return LerDTO(participante);
        }

        public static void ValidarCadastro(CriarParticipanteDTO participanteDTO)
        {
            if (string.IsNullOrWhiteSpace(participanteDTO.Nome))
            {
                throw new DomainException("O nome do participante é obrigatório.");
            }
            if (string.IsNullOrWhiteSpace(participanteDTO.Email))
            {
                throw new DomainException("O email é obrigatória.");
            }
        }

        public LerParticipanteDTO Adicionar(CriarParticipanteDTO participanteDTO)
        {
            ValidarCadastro(participanteDTO);

            if (_repository.ParticipanteExiste(participanteDTO.Nome))
            {
                throw new DomainException("Já existe um palestrante com esse nome.");
            }

            Participante participante = new Participante
            {
                Nome = participanteDTO.Nome,
                Email = participanteDTO.Email
            };

            _repository.Adicionar(participante);
            return LerDTO(participante);
        }

        public LerParticipanteDTO Atualizar(int id, AtualizarParticipanteDTO atualizarParticipanteDTO)
        {
            Participante participanteBanco = _repository.ObterPorId(id);

            participanteBanco.Nome = atualizarParticipanteDTO.Nome;
            participanteBanco.Email = atualizarParticipanteDTO.Email;

            _repository.Atualizar(participanteBanco);

            return LerDTO(participanteBanco);
        }

        public void Deletar(int id)
        {
            Participante participante = _repository.ObterPorId(id);

            if (participante == null)
            {
                throw new DomainException("Usuário não encontrado");
            }

            _repository.Deletar(id);
        }
    }
}
