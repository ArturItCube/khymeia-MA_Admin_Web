using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Khymeia.Api;

[Table("AuditLog")]
public partial class AuditLog
{
    [Key]
    public long Id { get; set; }

    public DateTime Timestamp { get; set; }

    public int? UserId { get; set; }

    [StringLength(100)]
    public string ActionType { get; set; } = null!;

    [StringLength(100)]
    public string? TargetEntity { get; set; }

    [StringLength(255)]
    public string? TargetEntityId { get; set; }

    public string? DetailsJson { get; set; }

    [StringLength(45)]
    public string? IpAddress { get; set; }

    public bool Succeeded { get; set; }

    public int? HttpStatus { get; set; }

    [StringLength(50)]
    public string? RequestId { get; set; }

    [StringLength(50)]
    public string? CorrelationId { get; set; }

    [StringLength(50)]
    public string? ClientApp { get; set; }

    [StringLength(64)]
    public string? DeviceId { get; set; }

    [MaxLength(32)]
    public byte[]? PrevHash { get; set; }

    [MaxLength(32)]
    public byte[]? Hash { get; set; }

    [ForeignKey("UserId")]
    [InverseProperty("AuditLogs")]
    public virtual User? User { get; set; }
}
