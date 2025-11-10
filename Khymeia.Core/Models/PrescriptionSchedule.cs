using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Khymeia.Api;

[Table("PrescriptionSchedule")]
public partial class PrescriptionSchedule
{
    [Key]
    public int Id { get; set; }

    public int PrescriptionId { get; set; }

    public int DayOfWeek { get; set; }

    public TimeOnly TimeOfDay { get; set; }

    [StringLength(64)]
    public string TimeZone { get; set; } = null!;

    public string? RRule { get; set; }

    [ForeignKey("PrescriptionId")]
    [InverseProperty("PrescriptionSchedules")]
    public virtual Prescription Prescription { get; set; } = null!;
}
