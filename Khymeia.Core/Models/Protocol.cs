using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Khymeia.Api;

public partial class Protocol
{
    [Key]
    public int Id { get; set; }

    [StringLength(255)]
    public string Name { get; set; } = null!;

    public int? CreatedByDoctorId { get; set; }

    public int? StructureId { get; set; }

    public bool IsDeleted { get; set; }

    public DateTime? DeletedOn { get; set; }

    [ForeignKey("CreatedByDoctorId")]
    [InverseProperty("Protocols")]
    public virtual User? CreatedByDoctor { get; set; }

    [InverseProperty("Protocol")]
    public virtual ICollection<ProtocolExerciseLink> ProtocolExerciseLinks { get; set; } = new List<ProtocolExerciseLink>();

    [ForeignKey("StructureId")]
    [InverseProperty("Protocols")]
    public virtual Structure? Structure { get; set; }
}
