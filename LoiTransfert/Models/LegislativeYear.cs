using System;
using System.Collections.Generic;

namespace LoiTransfert.Models;

public partial class LegislativeYear
{
    public Guid Id { get; set; }

    public string? Label { get; set; }

    public Guid? LegislativeId { get; set; }

    public virtual Legislative? Legislative { get; set; }

    public virtual ICollection<LegislativeSession> LegislativeSessions { get; set; } = new List<LegislativeSession>();
}
