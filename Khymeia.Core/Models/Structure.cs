using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Khymeia.Api;

public partial class Structure
{
    [Key]
    public int Id { get; set; }

    [StringLength(255)]
    public string Name { get; set; } = null!;

    [StringLength(500)]
    public string? Address { get; set; }

    public int MaxActivePatients { get; set; }

    public bool IsDeleted { get; set; }

    public DateTime? DeletedOn { get; set; }

    [InverseProperty("Structure")]
    public virtual ICollection<Protocol> Protocols { get; set; } = new List<Protocol>();

    [InverseProperty("Structure")]
    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
