using System;
using System.Collections.Generic;

namespace LoiTransfert.Models;

public partial class PhaseLawId
{
    public Guid Id { get; set; }

    public Guid? LawId { get; set; }

    public Guid? PhaseId { get; set; }

    public string? Statu { get; set; }

    public virtual Law? Law { get; set; }

    public virtual Phase? Phase { get; set; }
}
