using Microsoft.EntityFrameworkCore;
using SistemaEventos.Contexts;
using SistemaEventos.Domains;
using SistemaEventos.Interfaces;

namespace SistemaEventos.Repository
{
    public class PalestranteRepository : IPalestranteRepository
    {
        private readonly SistemaEventosContext _context;

        public PalestranteRepository(SistemaEventosContext context)
        {
            _context = context;
        }

        public List<Palestrante> Listar()
        {
            List<Palestrante> palestrantes = _context.Palestrante.Include(palestranteDb => palestranteDb.Evento).ToList();
            return palestrantes;
        }

        public Palestrante ObterPorId(int id)
        {
            Palestrante? palestrantes = _context.Palestrante.Include(palestranteDb => palestranteDb.Evento).FirstOrDefault(palestranteDb => palestranteDb.PalestranteID == id);
            return palestrantes;
        }

        public bool PalestranteExiste(string nome, int? IdAtualPalestrante = null)
        {
            var palestranteConsultado = _context.Palestrante.AsQueryable();

            if (IdAtualPalestrante.HasValue)
            {
                palestranteConsultado = palestranteConsultado.Where(p => p.PalestranteID != IdAtualPalestrante.Value);
            }

            return palestranteConsultado.Any(pales => pales.Nome == nome);
        }
        
        public void Adicionar(Palestrante palestrante)
        {
            _context.Palestrante.Add(palestrante);
            _context.SaveChanges();
        }

        public void Atualizar(Palestrante palestrante)
        {
            Palestrante? palestranteBanco = _context.Palestrante.Include(aux => aux.Evento).FirstOrDefault(Aux => Aux.PalestranteID == palestrante.PalestranteID);

            if (palestranteBanco == null)
            {
                return;
            }
        palestranteBanco.Nome = palestrante.Nome;
        palestranteBanco.Especialidade = palestrante.Especialidade;

        _context.SaveChanges();
        }

        public void Excluir(int id)
        {
            Palestrante? palestranteBanco = _context.Palestrante.FirstOrDefault(Aux => Aux.PalestranteID == id);

            if (palestranteBanco == null)
            {
                return;
            }

            _context.Palestrante.Remove(palestranteBanco);
            _context.SaveChanges();
        }
    }
}
