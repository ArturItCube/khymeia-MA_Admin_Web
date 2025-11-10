using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Khymeia.Api;

[Index("DoctorId", "PatientId", Name = "UK_Conversations_MedicoPaziente", IsUnique = true)]
public partial class Conversation
{
    [Key]
    public int Id { get; set; }

    public int DoctorId { get; set; }

    public int PatientId { get; set; }

    [InverseProperty("Conversation")]
    public virtual ICollection<ChatMessage> ChatMessages { get; set; } = new List<ChatMessage>();

    [ForeignKey("DoctorId")]
    [InverseProperty("ConversationDoctors")]
    public virtual User Doctor { get; set; } = null!;

    [ForeignKey("PatientId")]
    [InverseProperty("ConversationPatients")]
    public virtual User Patient { get; set; } = null!;
}
