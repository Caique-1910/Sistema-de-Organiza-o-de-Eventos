using System;
using System.Collections.Generic;

namespace SistemaEventos.Domains;

public partial class Evento
{
    public int EventoID { get; set; }

    public string Nome { get; set; } = null!;

    public DateOnly Data { get; set; }

    public string Local { get; set; } = null!;

    public virtual ICollection<Inscricao> Inscricao { get; set; } = new List<Inscricao>();

    public virtual ICollection<Log_AlteracaoEvento> Log_AlteracaoEvento { get; set; } = new List<Log_AlteracaoEvento>();

    public virtual ICollection<Palestrante> Palestrante { get; set; } = new List<Palestrante>();
}
