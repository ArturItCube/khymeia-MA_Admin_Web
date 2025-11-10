using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Khymeia.Api;

[Table("ProtocolExerciseLink")]
[Index("ProtocolId", "SequenceOrder", Name = "UX_Protocol_Seq", IsUnique = true)]
public partial class ProtocolExerciseLink
{
    [Key]
    public int Id { get; set; }

    public int ProtocolId { get; set; }

    public int ExerciseVersionId { get; set; }

    public string? ExerciseOptionsJson { get; set; }

    public int SequenceOrder { get; set; }

    [ForeignKey("ExerciseVersionId")]
    [InverseProperty("ProtocolExerciseLinks")]
    public virtual ExerciseVersion ExerciseVersion { get; set; } = null!;

    [ForeignKey("ProtocolId")]
    [InverseProperty("ProtocolExerciseLinks")]
    public virtual Protocol Protocol { get; set; } = null!;
}
