using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Khymeia.Api;

[Index("PatientId", Name = "IX_Prescriptions_Patient")]
public partial class Prescription
{
    [Key]
    public int Id { get; set; }

    public int PatientId { get; set; }

    public int CreatedByDoctorId { get; set; }

    [StringLength(255)]
    public string Name { get; set; } = null!;

    public DateOnly StartDate { get; set; }

    public DateOnly EndDate { get; set; }

    public bool IsDeleted { get; set; }

    public DateTime? DeletedOn { get; set; }

    [ForeignKey("CreatedByDoctorId")]
    [InverseProperty("PrescriptionCreatedByDoctors")]
    public virtual User CreatedByDoctor { get; set; } = null!;

    [ForeignKey("PatientId")]
    [InverseProperty("PrescriptionPatients")]
    public virtual User Patient { get; set; } = null!;

    [InverseProperty("Prescription")]
    public virtual ICollection<PrescriptionExerciseLink> PrescriptionExerciseLinks { get; set; } = new List<PrescriptionExerciseLink>();

    [InverseProperty("Prescription")]
    public virtual ICollection<PrescriptionSchedule> PrescriptionSchedules { get; set; } = new List<PrescriptionSchedule>();
}
