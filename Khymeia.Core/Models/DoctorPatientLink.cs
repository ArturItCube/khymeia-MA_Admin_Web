using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Khymeia.Api;

[PrimaryKey("DoctorId", "PatientId")]
[Table("DoctorPatientLink")]
public partial class DoctorPatientLink
{
    [Key]
    public int DoctorId { get; set; }

    [Key]
    public int PatientId { get; set; }
}
