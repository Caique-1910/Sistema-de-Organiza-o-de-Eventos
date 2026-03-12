using Microsoft.EntityFrameworkCore;
using SistemaEventos.Contexts;
using SistemaEventos.Domains;
using SistemaEventos.Interfaces;

namespace SistemaEventos.Repository
{
    public class EventoRepository : IEventoRepository
    {
        private readonly SistemaEventosContext _context;

        public EventoRepository(SistemaEventosContext context)
        {
            _context = context;
        }

        public List<Evento> Listar()
        {
            List<Evento> eventos = _context.Evento.Include(eventoDb => eventoDb.Palestrante).ToList();
            return eventos;
        }

        public Evento ObterPorId(int id)
        {
            Evento? eventos = _context.Evento.Include(eventoDb => eventoDb.Palestrante).FirstOrDefault(eventoDb => eventoDb.EventoID == id);
            return eventos;
        }

        public bool EventoExiste(string nome, int? idEventoAtual = null)
        {
            var eventoConsultado = _context.Evento.AsQueryable();

            if (idEventoAtual.HasValue)
            {
                eventoConsultado = eventoConsultado.Where(e => e.EventoID != idEventoAtual.Value);
            }

            return eventoConsultado.Any(evento => evento.Nome == nome);
        }

        public void Adicionar(Evento evento, List<int> palestrantes)
        {
            List<Palestrante> palestrantesConsultados = _context.Palestrante.Where(p => palestrantes.Contains(p.PalestranteID)).ToList();

            evento.Palestrante = palestrantesConsultados;

            evento.Palestrante = palestrantesConsultados;

            _context.Evento.Add(evento);
            _context.SaveChanges();
        }

        public void Atualizar(Evento evento, List<int> palestrantesIds)
        {
            Evento? eventoBanco = _context.Evento.Include(evento => evento.Palestrante).FirstOrDefault(eventoAux => eventoAux.EventoID == evento.EventoID);

            if (eventoBanco == null)
            {
                return;
            }

            eventoBanco.Nome = evento.Nome;
            eventoBanco.Data = evento.Data;
            eventoBanco.Local = evento.Local;

            var palestrantes = _context.Palestrante.Where(palestrante => palestrantesIds.Contains(palestrante.PalestranteID)).ToList();

            eventoBanco.Palestrante.Clear(); // Limpa as categorias atuais do produto e não apaga as categorias do banco, só remove o vinculo entre produto e categoria

            foreach (var palestrante in palestrantes)
            {
                eventoBanco.Palestrante.Add(palestrante);
            }

            _context.SaveChanges();
        }

        public void Deletar(int id)
        {
            Evento? eventoBanco = _context.Evento.FirstOrDefault(eventoAux => eventoAux.EventoID == id);

            if (eventoBanco == null)
            {
                return;
            }
            _context.Evento.Remove(eventoBanco);
            _context.SaveChanges();
        }
    }
}
