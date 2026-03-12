using System;
using System.Collections.Generic;

namespace SistemaEventos.Domains;

public partial class Inscricao
{
    public int InscricaoID { get; set; }

    public int IdParticipante { get; set; }

    public int IdEvento { get; set; }

    public virtual Evento IdEventoNavigation { get; set; } = null!;

    public virtual Participante IdParticipanteNavigation { get; set; } = null!;
}
