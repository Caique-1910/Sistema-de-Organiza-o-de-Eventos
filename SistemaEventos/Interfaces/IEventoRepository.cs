using SistemaEventos.Domains;

namespace SistemaEventos.Interfaces
{
    public interface IEventoRepository
    {
        List<Evento> Listar();
        Evento ObterPorId(int id);
        bool EventoExiste(string nome, int?  idEventoAtual = null);
        void Adicionar(Evento evento);
        void Atualizar(Evento evento);
        void Deletar(int id);
    }
}
