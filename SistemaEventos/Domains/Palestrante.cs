using System;
using System.Collections.Generic;

namespace SistemaEventos.Domains;

public partial class Palestrante
{
    public int PalestranteID { get; set; }

    public string Nome { get; set; } = null!;

    public string? Especialidade { get; set; }

    public virtual ICollection<Evento> Evento { get; set; } = new List<Evento>();
}
