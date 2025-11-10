using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Khymeia.Api;

[Index("StructureId", "Role", Name = "IX_Users_Structure_Role")]
public partial class User
{
    [Key]
    public int Id { get; set; }

    public int? StructureId { get; set; }

    [StringLength(256)]
    public string Username { get; set; } = null!;

    [StringLength(256)]
    public string? Email { get; set; }

    public string? PasswordHash { get; set; }

    [StringLength(256)]
    public string? EntraIdObjectId { get; set; }

    [StringLength(100)]
    public string? FirstName { get; set; }

    [StringLength(100)]
    public string? LastName { get; set; }

    public int Role { get; set; }

    public bool IsDeleted { get; set; }

    public DateTime? DeletedOn { get; set; }

    [InverseProperty("User")]
    public virtual ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();

    [InverseProperty("Sender")]
    public virtual ICollection<ChatMessage> ChatMessages { get; set; } = new List<ChatMessage>();

    [InverseProperty("Doctor")]
    public virtual ICollection<Conversation> ConversationDoctors { get; set; } = new List<Conversation>();

    [InverseProperty("Patient")]
    public virtual ICollection<Conversation> ConversationPatients { get; set; } = new List<Conversation>();

    [InverseProperty("User")]
    public virtual DoctorProfile? DoctorProfile { get; set; }

    [InverseProperty("Patient")]
    public virtual ICollection<ExerciseResult> ExerciseResults { get; set; } = new List<ExerciseResult>();

    [InverseProperty("User")]
    public virtual PatientProfile? PatientProfile { get; set; }

    [InverseProperty("CreatedByDoctor")]
    public virtual ICollection<Prescription> PrescriptionCreatedByDoctors { get; set; } = new List<Prescription>();

    [InverseProperty("Patient")]
    public virtual ICollection<Prescription> PrescriptionPatients { get; set; } = new List<Prescription>();

    [InverseProperty("CreatedByDoctor")]
    public virtual ICollection<Protocol> Protocols { get; set; } = new List<Protocol>();

    [ForeignKey("StructureId")]
    [InverseProperty("Users")]
    public virtual Structure? Structure { get; set; }
}
