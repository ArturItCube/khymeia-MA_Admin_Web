using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Khymeia.Api;

[Table("PrescriptionExerciseLink")]
[Index("PrescriptionId", "SequenceOrder", Name = "UX_Presc_Seq", IsUnique = true)]
public partial class PrescriptionExerciseLink
{
    [Key]
    public int Id { get; set; }

    public int PrescriptionId { get; set; }

    public int ExerciseVersionId { get; set; }

    public string? ExerciseOptionsJson { get; set; }

    public int SequenceOrder { get; set; }

    [InverseProperty("PrescriptionExercise")]
    public virtual ICollection<ExerciseResult> ExerciseResults { get; set; } = new List<ExerciseResult>();

    [ForeignKey("ExerciseVersionId")]
    [InverseProperty("PrescriptionExerciseLinks")]
    public virtual ExerciseVersion ExerciseVersion { get; set; } = null!;

    [ForeignKey("PrescriptionId")]
    [InverseProperty("PrescriptionExerciseLinks")]
    public virtual Prescription Prescription { get; set; } = null!;
}
