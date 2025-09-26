using System;
using System.Collections.Generic;

namespace LoiTransfert.Models;

public partial class LegislativeSession
{
    public Guid Id { get; set; }

    public string? Label { get; set; }

    public Guid? IdYear { get; set; }

    public int? IdBdorgane { get; set; }

    public virtual LegislativeYear? IdYearNavigation { get; set; }

    public virtual ICollection<Law> Laws { get; set; } = new List<Law>();
}
