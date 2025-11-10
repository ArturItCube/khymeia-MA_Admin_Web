using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Khymeia.Api;

[Index("UserId", "ExpiresAt", Name = "IX_Sess_User")]
public partial class AuthSession
{
    [Key]
    public long Id { get; set; }

    public int UserId { get; set; }

    [StringLength(64)]
    public string? DeviceId { get; set; }

    [MaxLength(64)]
    public byte[]? RefreshTokenHash { get; set; }

    public DateTime ExpiresAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? RevokedAt { get; set; }

    [StringLength(128)]
    public string? Reason { get; set; }
}
