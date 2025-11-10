using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Khymeia.Api;

[Table("PatientProfile")]
public partial class PatientProfile
{
    [Key]
    public int UserId { get; set; }

    public bool IsActive { get; set; }

    public DateOnly? DateOfBirth { get; set; }

    [ForeignKey("UserId")]
    [InverseProperty("PatientProfile")]
    public virtual User User { get; set; } = null!;
}
