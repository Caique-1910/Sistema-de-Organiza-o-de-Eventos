using Microsoft.EntityFrameworkCore;
using SistemaEventos.Contexts;
using SistemaEventos.Domains;
using SistemaEventos.Interfaces;

namespace SistemaEventos.Repository
{
    public class InscricaoRepository : IInscricaoRepository
    {
        private readonly SistemaEventosContext _context;

        public InscricaoRepository(SistemaEventosContext context)
        {
            _context = context;
        }

        public List<Inscricao> Listar()
        {
            List<Inscricao> inscricoes = _context.Inscricao.ToList();
            return inscricoes;
        }

        public Inscricao ObterPorId(int id)
        {
            Inscricao? inscricoes = _context.Inscricao.FirstOrDefault(Db => Db.InscricaoID == id);
            return inscricoes;
        }

       

        public void Adicionar(Inscricao inscricao)
        {
            _context.Inscricao.Add(inscricao);
            _context.SaveChanges();
        }

      

        public void Deletar(int id)
        {
            Inscricao? inscricaoBanco = _context.Inscricao.FirstOrDefault(Aux => Aux.InscricaoID == id);

            if (inscricaoBanco == null)
            {
                return;
            }

            _context.Inscricao.Remove(inscricaoBanco);
            _context.SaveChanges();
        }
    }
}
