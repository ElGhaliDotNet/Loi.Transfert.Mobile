using System;
using System.Collections.Generic;

namespace LoiTransfert.Models;

public partial class AmendmentContent
{
    public Guid Id { get; set; }

    public Guid? AmendmentId { get; set; }

    public string? Content { get; set; }

    public virtual Amendment? Amendment { get; set; }
}
