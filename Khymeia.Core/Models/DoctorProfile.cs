using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Khymeia.Api;

[Table("DoctorProfile")]
public partial class DoctorProfile
{
    [Key]
    public int UserId { get; set; }

    [StringLength(255)]
    public string? Specialization { get; set; }

    [StringLength(100)]
    public string? RegistrationNumber { get; set; }

    [ForeignKey("UserId")]
    [InverseProperty("DoctorProfile")]
    public virtual User User { get; set; } = null!;
}
