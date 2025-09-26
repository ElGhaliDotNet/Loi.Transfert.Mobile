using System;
using System.Collections.Generic;

namespace LoiTransfert.Models;

public partial class Document
{
    public Guid Id { get; set; }

    public string Path { get; set; } = null!;

    public Guid LawId { get; set; }

    public string? Type { get; set; }

    public string? DocumentName { get; set; }
}
