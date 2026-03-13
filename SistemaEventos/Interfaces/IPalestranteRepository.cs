using SistemaEventos.Domains;

namespace SistemaEventos.Interfaces
{
    public interface IPalestranteRepository
    {
            List<Palestrante> Listar();
            Palestrante ObterPorId(int id);
            void Adicionar(Palestrante palestrante);
            void Atualizar(Palestrante palestrante);
            void Excluir(int id);
            bool PalestranteExiste(string nome, int? idAtualPalestrante = null);
    }
}
