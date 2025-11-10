using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Khymeia.Api;

public partial class ExerciseVersion
{
    [Key]
    public int Id { get; set; }

    public int ExerciseId { get; set; }

    [StringLength(50)]
    public string VersionNumber { get; set; } = null!;

    public string FilePath { get; set; } = null!;

    public string? DefaultOptionsJson { get; set; }

    public DateTime UploadTimestamp { get; set; }

    [ForeignKey("ExerciseId")]
    [InverseProperty("ExerciseVersions")]
    public virtual Exercise Exercise { get; set; } = null!;

    [InverseProperty("ExerciseVersion")]
    public virtual ICollection<PrescriptionExerciseLink> PrescriptionExerciseLinks { get; set; } = new List<PrescriptionExerciseLink>();

    [InverseProperty("ExerciseVersion")]
    public virtual ICollection<ProtocolExerciseLink> ProtocolExerciseLinks { get; set; } = new List<ProtocolExerciseLink>();
}
