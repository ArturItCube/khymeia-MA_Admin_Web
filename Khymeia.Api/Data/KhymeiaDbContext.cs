using System;
using System.Collections.Generic;
using Khymeia.Api;
using Microsoft.EntityFrameworkCore;

namespace Khymeia.Api.Data;

public partial class KhymeiaDbContext : DbContext
{
    public KhymeiaDbContext()
    {
    }

    public KhymeiaDbContext(DbContextOptions<KhymeiaDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AuditLog> AuditLogs { get; set; }

    public virtual DbSet<AuthSession> AuthSessions { get; set; }

    public virtual DbSet<ChatMessage> ChatMessages { get; set; }

    public virtual DbSet<Conversation> Conversations { get; set; }

    public virtual DbSet<DoctorPatientLink> DoctorPatientLinks { get; set; }

    public virtual DbSet<DoctorProfile> DoctorProfiles { get; set; }

    public virtual DbSet<Exercise> Exercises { get; set; }

    public virtual DbSet<ExerciseResult> ExerciseResults { get; set; }

    public virtual DbSet<ExerciseVersion> ExerciseVersions { get; set; }

    public virtual DbSet<Invitation> Invitations { get; set; }

    public virtual DbSet<Outbox> Outboxes { get; set; }

    public virtual DbSet<PatientProfile> PatientProfiles { get; set; }

    public virtual DbSet<Prescription> Prescriptions { get; set; }

    public virtual DbSet<PrescriptionExerciseLink> PrescriptionExerciseLinks { get; set; }

    public virtual DbSet<PrescriptionSchedule> PrescriptionSchedules { get; set; }

    public virtual DbSet<Protocol> Protocols { get; set; }

    public virtual DbSet<ProtocolExerciseLink> ProtocolExerciseLinks { get; set; }

    public virtual DbSet<PushDevice> PushDevices { get; set; }

    public virtual DbSet<Structure> Structures { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=KhymeiaDb_Dev;Trusted_Connection=True;Encrypt=False");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.Property(e => e.Succeeded).HasDefaultValue(true);
            entity.Property(e => e.Timestamp).HasDefaultValueSql("(getutcdate())");

            entity.HasOne(d => d.User).WithMany(p => p.AuditLogs).HasConstraintName("FK_AuditLog_Users");
        });

        modelBuilder.Entity<AuthSession>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__AuthSess__3214EC07B5733139");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
        });

        modelBuilder.Entity<ChatMessage>(entity =>
        {
            entity.Property(e => e.Timestamp).HasDefaultValueSql("(getutcdate())");

            entity.HasOne(d => d.Conversation).WithMany(p => p.ChatMessages).HasConstraintName("FK_ChatMessages_Conversations");

            entity.HasOne(d => d.Sender).WithMany(p => p.ChatMessages)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ChatMessages_Users_Sender");
        });

        modelBuilder.Entity<Conversation>(entity =>
        {
            entity.HasOne(d => d.Doctor).WithMany(p => p.ConversationDoctors)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Conversations_Users_Medico");

            entity.HasOne(d => d.Patient).WithMany(p => p.ConversationPatients)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Conversations_Users_Paziente");
        });

        modelBuilder.Entity<DoctorProfile>(entity =>
        {
            entity.Property(e => e.UserId).ValueGeneratedNever();

            entity.HasOne(d => d.User).WithOne(p => p.DoctorProfile).HasConstraintName("FK_DoctorProfile_User");
        });

        modelBuilder.Entity<ExerciseResult>(entity =>
        {
            entity.HasIndex(e => new { e.PatientId, e.IdempotencyKey }, "UX_Results_Patient_Idem")
                .IsUnique()
                .HasFilter("([IdempotencyKey] IS NOT NULL)");

            entity.Property(e => e.ExecutionTimestamp).HasDefaultValueSql("(getutcdate())");

            entity.HasOne(d => d.Patient).WithMany(p => p.ExerciseResults)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ExerciseResults_Users_Paziente");

            entity.HasOne(d => d.PrescriptionExercise).WithMany(p => p.ExerciseResults)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ExerciseResults_PrescriptionExerciseLink");
        });

        modelBuilder.Entity<ExerciseVersion>(entity =>
        {
            entity.Property(e => e.UploadTimestamp).HasDefaultValueSql("(getutcdate())");

            entity.HasOne(d => d.Exercise).WithMany(p => p.ExerciseVersions).HasConstraintName("FK_ExerciseVersions_Exercises");
        });

        modelBuilder.Entity<Invitation>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Invitati__3214EC07C94B5012");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.ExpiresAt).HasDefaultValueSql("(dateadd(day,(7),sysutcdatetime()))");
        });

        modelBuilder.Entity<Outbox>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Outbox__3214EC07682C8D52");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.NextAttemptAt).HasDefaultValueSql("(sysutcdatetime())");
        });

        modelBuilder.Entity<PatientProfile>(entity =>
        {
            entity.Property(e => e.UserId).ValueGeneratedNever();
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.User).WithOne(p => p.PatientProfile).HasConstraintName("FK_PatientProfile_User");
        });

        modelBuilder.Entity<Prescription>(entity =>
        {
            entity.HasOne(d => d.CreatedByDoctor).WithMany(p => p.PrescriptionCreatedByDoctors)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Prescriptions_Users_Medico");

            entity.HasOne(d => d.Patient).WithMany(p => p.PrescriptionPatients)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Prescriptions_Users_Paziente");
        });

        modelBuilder.Entity<PrescriptionExerciseLink>(entity =>
        {
            entity.HasOne(d => d.ExerciseVersion).WithMany(p => p.PrescriptionExerciseLinks)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PrescriptionExerciseLink_ExerciseVersions");

            entity.HasOne(d => d.Prescription).WithMany(p => p.PrescriptionExerciseLinks).HasConstraintName("FK_PrescriptionExerciseLink_Prescriptions");
        });

        modelBuilder.Entity<PrescriptionSchedule>(entity =>
        {
            entity.Property(e => e.TimeZone).HasDefaultValue("Europe/Rome");

            entity.HasOne(d => d.Prescription).WithMany(p => p.PrescriptionSchedules).HasConstraintName("FK_PrescriptionSchedule_Prescriptions");
        });

        modelBuilder.Entity<Protocol>(entity =>
        {
            entity.HasOne(d => d.CreatedByDoctor).WithMany(p => p.Protocols).HasConstraintName("FK_Protocols_Users_CreatedBy");

            entity.HasOne(d => d.Structure).WithMany(p => p.Protocols).HasConstraintName("FK_Protocols_Structures");
        });

        modelBuilder.Entity<ProtocolExerciseLink>(entity =>
        {
            entity.HasOne(d => d.ExerciseVersion).WithMany(p => p.ProtocolExerciseLinks)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ProtocolExerciseLink_ExerciseVersions");

            entity.HasOne(d => d.Protocol).WithMany(p => p.ProtocolExerciseLinks).HasConstraintName("FK_ProtocolExerciseLink_Protocols");
        });

        modelBuilder.Entity<PushDevice>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__PushDevi__3214EC071EE66E47");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(e => e.Email, "UX_Users_Email_Active")
                .IsUnique()
                .HasFilter("([Email] IS NOT NULL AND [IsDeleted]=(0))");

            entity.HasIndex(e => e.Username, "UX_Users_Username_Active")
                .IsUnique()
                .HasFilter("([IsDeleted]=(0))");

            entity.HasOne(d => d.Structure).WithMany(p => p.Users).HasConstraintName("FK_Users_Structures");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
