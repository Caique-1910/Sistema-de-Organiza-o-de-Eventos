using SistemaEventos.Domains;

namespace SistemaEventos.Interfaces
{
    public interface IInscricaoRepository
    {
        List<Inscricao> Listar();
        Inscricao ObterPorId(int id);
        void Adicionar(Inscricao inscricao);
        void Deletar(int id);
    }
}
