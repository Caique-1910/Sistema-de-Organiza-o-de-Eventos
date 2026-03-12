using SistemaEventos.Domains;

namespace SistemaEventos.Interfaces
{
    public interface IEventoRepository
    {
        List<Evento> Listar();
        Evento ObterPorId(int id);
        bool EventoExiste(string nome, int?  idEventoAtual = null);
        void Adicionar(Evento evento, List<int> palestrantesIds);
        void Atualizar(Evento evento, List<int> palestrantesIds);
        void Deletar(int id);
    }
}
