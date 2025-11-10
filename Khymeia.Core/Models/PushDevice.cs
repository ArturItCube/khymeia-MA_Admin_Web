using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Khymeia.Api;

[Index("UserId", "IsRevoked", Name = "IX_Push_User")]
public partial class PushDevice
{
    [Key]
    public long Id { get; set; }

    public int UserId { get; set; }

    [StringLength(32)]
    public string Provider { get; set; } = null!;

    [StringLength(64)]
    public string? DeviceId { get; set; }

    [StringLength(512)]
    public string Token { get; set; } = null!;

    [StringLength(32)]
    public string? Platform { get; set; }

    public DateTime? LastSeenAt { get; set; }

    public bool IsRevoked { get; set; }

    public DateTime CreatedAt { get; set; }
}
