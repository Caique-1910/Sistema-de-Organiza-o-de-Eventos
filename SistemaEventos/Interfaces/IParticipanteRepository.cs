using SistemaEventos.Domains;

namespace SistemaEventos.Interfaces
{
    public interface IParticipanteRepository
    {
        List<Participante> Listar();
        Participante ObterPorId(int id);
        bool ParticipanteExiste(string nome, int? idPartcipanteAtual = null);
        void Adicionar(Participante participante);
        void Atualizar(Participante participante ,int id);
        void Deletar(int id);
    }
}
