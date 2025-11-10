using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Khymeia.Api;

public partial class Exercise
{
    [Key]
    public int Id { get; set; }

    [StringLength(255)]
    public string Name { get; set; } = null!;

    [StringLength(100)]
    public string? Category { get; set; }

    public string? Description { get; set; }

    public string? ThumbnailUrl { get; set; }

    [InverseProperty("Exercise")]
    public virtual ICollection<ExerciseVersion> ExerciseVersions { get; set; } = new List<ExerciseVersion>();
}
