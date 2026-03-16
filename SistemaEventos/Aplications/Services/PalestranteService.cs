using SistemaEventos.Aplications.Conversoes;
using SistemaEventos.Domains;
using SistemaEventos.DTOs.PalestranteDto;
using SistemaEventos.Exceptions;
using SistemaEventos.Interfaces;

namespace SistemaEventos.Aplications.Services
{
    public class PalestranteService
    {
        private readonly IPalestranteRepository _repository;

        public PalestranteService(IPalestranteRepository repository)
        {
            _repository = repository;
        }

        private static LerPalestranteDTO LerDTO(Palestrante palestrante)
        {
            LerPalestranteDTO lerPalestrante = new LerPalestranteDTO
            {
                PalestranteID = palestrante.PalestranteID,
                Nome = palestrante.Nome,
                Especialidade = palestrante.Especialidade,
                Eventos = palestrante.Evento.Select(e => e.Nome).ToList()
            };

            return lerPalestrante;
        }


        public List<Palestrante> Listar()
        {
            List<Palestrante> palestrantes = _repository.Listar();
            List<LerPalestranteDTO> palestranteDto = palestrantes.Select(palestranteDb => LerDTO(palestranteDb)).ToList();
            return palestrantes;
        }

        public LerPalestranteDTO ObterPorId(int id)
        {
            Palestrante palestrante = _repository.ObterPorId(id);

            if (palestrante == null)
            {
                throw new DomainException("Palestrante não encontrado.");
            }

            return LerDTO(palestrante);
        }

        public static void ValidarCadastro(CriarPalestranteDTO palestranteDTO)
        {
            if (string.IsNullOrWhiteSpace(palestranteDTO.Nome))
            {
                throw new DomainException("O nome do palestrante é obrigatório.");
            }
            if (string.IsNullOrWhiteSpace(palestranteDTO.Especialidade))
            {
                throw new DomainException("A especialidade do palestrante é obrigatória.");
            }
        }

        public LerPalestranteDTO Adicionar(CriarPalestranteDTO palestranteDTO)
        {
            ValidarCadastro(palestranteDTO);

            if (_repository.PalestranteExiste(palestranteDTO.Nome))
            {
                throw new DomainException("Já existe um palestrante com esse nome.");
            }

            Palestrante palestrante = new Palestrante
            {
                Nome = palestranteDTO.Nome,
                Especialidade = palestranteDTO.Especialidade
            };

            _repository.Adicionar(palestrante);
            return LerDTO(palestrante);
        }

        public LerPalestranteDTO Atualizar(int id, AtualizarPalestranteDTO atualizarPalestranteDTO)
        {
            Palestrante? palestranteBanco = _repository.ObterPorId(id);

            palestranteBanco.Nome = atualizarPalestranteDTO.Nome;
            palestranteBanco.Especialidade = atualizarPalestranteDTO.Especialidade;

            _repository.Atualizar(palestranteBanco);

            return LerDTO(palestranteBanco);
        }

        public void Excluir(int id)
        {
            Palestrante palestrante = _repository.ObterPorId(id);

            if (palestrante == null)
            {
                throw new DomainException("Usuário não encontrado");
            }

            _repository.Excluir(id);
        }
    }
}
