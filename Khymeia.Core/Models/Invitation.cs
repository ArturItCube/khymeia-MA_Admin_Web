using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Khymeia.Api;

[Index("Email", Name = "IX_Inv_Email")]
[Index("Token", Name = "UX_Inv_Token", IsUnique = true)]
public partial class Invitation
{
    [Key]
    public long Id { get; set; }

    [StringLength(256)]
    public string Email { get; set; } = null!;

    [StringLength(50)]
    public string Role { get; set; } = null!;

    public int? StructureId { get; set; }

    [StringLength(128)]
    public string Token { get; set; } = null!;

    public DateTime ExpiresAt { get; set; }

    public DateTime? AcceptedAt { get; set; }

    public DateTime? RevokedAt { get; set; }

    public int CreatedByUserId { get; set; }

    public DateTime CreatedAt { get; set; }

    [StringLength(512)]
    public string? Notes { get; set; }
}
