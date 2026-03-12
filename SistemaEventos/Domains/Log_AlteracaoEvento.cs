using System;
using System.Collections.Generic;

namespace SistemaEventos.Domains;

public partial class Log_AlteracaoEvento
{
    public int LogAlteracaoEvento { get; set; }

    public int IdEvento { get; set; }

    public string? LocalAnterior { get; set; }

    public DateOnly? DataAnterior { get; set; }

    public virtual Evento IdEventoNavigation { get; set; } = null!;
}
