using Microsoft.EntityFrameworkCore;
using SistemaEventos.Contexts;
using SistemaEventos.Domains;
using SistemaEventos.Interfaces;

namespace SistemaEventos.Repository
{
    public class ParticipanteRepository : IParticipanteRepository
    {
        private readonly SistemaEventosContext _context;

        public ParticipanteRepository(SistemaEventosContext context)
        {
            _context = context;
        }

        public List<Participante> Listar()
        {
            List<Participante> participantes = _context.Participante.ToList();
            return participantes;
        }

        public Participante ObterPorId(int id)
        {
            Participante? participantes = _context.Participante.FirstOrDefault(pDb => pDb.ParticipanteID == id);
            return participantes;
        }

        public bool ParticipanteExiste(string nome, int? idParticipanteAtual = null)
        {
            var participanteConsultado = _context.Participante.AsQueryable();

            if (idParticipanteAtual.HasValue)
            {
                participanteConsultado = participanteConsultado.Where(p => p.ParticipanteID != idParticipanteAtual.Value);
            }

            return participanteConsultado.Any(p => p.Nome == nome);
        }

        public void Adicionar(Participante participante)
        {
            
            _context.Participante.Add(participante);
            _context.SaveChanges();
        }

        public void Atualizar(Participante participante, int id)
        {
            Participante? participanteBanco = _context.Participante.FirstOrDefault(Aux => Aux.ParticipanteID == participante.ParticipanteID);

            if (participanteBanco == null)
            {
                return;
            }

            participanteBanco.Nome = participante.Nome;
            participanteBanco.Email = participante.Email;


            _context.SaveChanges();
        }

        public void Deletar(int id)
        {
            Participante? participanteBanco = _context.Participante.FirstOrDefault(Aux => Aux.ParticipanteID == id);

            if (participanteBanco == null)
            {
                return;
            }

            _context.Participante.Remove(participanteBanco);
            _context.SaveChanges();
        }


    }
}
