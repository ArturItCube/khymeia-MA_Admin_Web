using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Khymeia.Api;

[Index("PatientId", "ExecutionTimestamp", Name = "IX_Results_Patient_Time", IsDescending = new[] { false, true })]
public partial class ExerciseResult
{
    [Key]
    public long Id { get; set; }

    public int PrescriptionExerciseId { get; set; }

    public int PatientId { get; set; }

    public DateTime ExecutionTimestamp { get; set; }

    public string ResultJson { get; set; } = null!;

    public bool IsCompleted { get; set; }

    public int? Score { get; set; }

    [StringLength(64)]
    public string? IdempotencyKey { get; set; }

    [ForeignKey("PatientId")]
    [InverseProperty("ExerciseResults")]
    public virtual User Patient { get; set; } = null!;

    [ForeignKey("PrescriptionExerciseId")]
    [InverseProperty("ExerciseResults")]
    public virtual PrescriptionExerciseLink PrescriptionExercise { get; set; } = null!;
}
