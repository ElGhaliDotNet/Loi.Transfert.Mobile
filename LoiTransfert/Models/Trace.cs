using System;
using System.Collections.Generic;

namespace LoiTransfert.Models;

public partial class Trace
{
    public Guid Id { get; set; }

    public string? Operation { get; set; }

    public DateTime? DateOperation { get; set; }

    public Guid? UserId { get; set; }
}
