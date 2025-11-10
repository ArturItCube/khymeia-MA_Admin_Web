using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Khymeia.Api;

[Table("Outbox")]
[Index("ProcessedAt", "NextAttemptAt", Name = "IX_Outbox_Next")]
public partial class Outbox
{
    [Key]
    public long Id { get; set; }

    [StringLength(50)]
    public string Type { get; set; } = null!;

    public string Payload { get; set; } = null!;

    public int Attempts { get; set; }

    public DateTime NextAttemptAt { get; set; }

    public DateTime? ProcessedAt { get; set; }

    public DateTime CreatedAt { get; set; }
}
