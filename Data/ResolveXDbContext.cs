using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using ResolveX.Models;

namespace ResolveX.Data;

public partial class ResolveXDbContext : DbContext
{
    public ResolveXDbContext()
    {
    }

    public ResolveXDbContext(DbContextOptions<ResolveXDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Category> Categories { get; set; }

    public virtual DbSet<Company> Companies { get; set; }

    public virtual DbSet<CompanyMembership> CompanyMemberships { get; set; }

    public virtual DbSet<CompanyMembershipDetail> CompanyMembershipDetails { get; set; }

    public virtual DbSet<Department> Departments { get; set; }

    public virtual DbSet<Notification> Notifications { get; set; }

    public virtual DbSet<SlaPolicy> SlaPolicies { get; set; }

    public virtual DbSet<Ticket> Tickets { get; set; }

    public virtual DbSet<TicketAssignment> TicketAssignments { get; set; }

    public virtual DbSet<TicketAttachment> TicketAttachments { get; set; }

    public virtual DbSet<TicketComment> TicketComments { get; set; }

    public virtual DbSet<TicketStatusHistory> TicketStatusHistories { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=LAPTOP-8RBS3CR5\\SQLEXPRESS;Database=ResolveXDB;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.CategoryId).HasName("PK__Categori__19093A0B536E0F49");

            entity.HasIndex(e => new { e.CompanyId, e.CategoryName }, "UQ_Categories_Company_Category").IsUnique();

            entity.Property(e => e.CategoryName).HasMaxLength(100);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Description).HasMaxLength(300);
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Company).WithMany(p => p.Categories)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Categories_Companies");
        });

        modelBuilder.Entity<Company>(entity =>
        {
            entity.HasKey(e => e.CompanyId).HasName("PK__Companie__2D971CAC6C3D0AC4");

            entity.HasIndex(e => e.CompanyCode, "UQ__Companie__11A0134BD153E845").IsUnique();

            entity.Property(e => e.Address).HasMaxLength(300);
            entity.Property(e => e.ApprovalStatus)
                .HasMaxLength(20)
                .HasDefaultValue("Pending", "DF_Companies_ApprovalStatus");
            entity.Property(e => e.City)
                .HasMaxLength(100)
                .HasDefaultValue("Unknown", "DF_Companies_City");
            entity.Property(e => e.CompanyCode).HasMaxLength(50);
            entity.Property(e => e.CompanyEmail).HasMaxLength(150);
            entity.Property(e => e.CompanyName).HasMaxLength(150);
            entity.Property(e => e.CompanyType)
                .HasMaxLength(50)
                .HasDefaultValue("Other", "DF_Companies_CompanyType");
            entity.Property(e => e.Country)
                .HasMaxLength(100)
                .HasDefaultValue("India", "DF_Companies_Country");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Phone).HasMaxLength(20);
            entity.Property(e => e.PostalCode)
                .HasMaxLength(20)
                .HasDefaultValue("Unknown", "DF_Companies_PostalCode");
            entity.Property(e => e.State)
                .HasMaxLength(100)
                .HasDefaultValue("Unknown", "DF_Companies_State");
            entity.Property(e => e.Website).HasMaxLength(200);
        });

        modelBuilder.Entity<CompanyMembership>(entity =>
        {
            entity.HasKey(e => e.MembershipId).HasName("PK__CompanyM__92A78679C707BB58");

            entity.HasIndex(e => new { e.CompanyId, e.UserId }, "UQ_CompanyMemberships_Company_User").IsUnique();

            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.JoinedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Role).HasMaxLength(30);

            entity.HasOne(d => d.Company).WithMany(p => p.CompanyMemberships)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CompanyMemberships_Companies");

            entity.HasOne(d => d.Department).WithMany(p => p.CompanyMemberships)
                .HasForeignKey(d => d.DepartmentId)
                .HasConstraintName("FK_CompanyMemberships_Departments");

            entity.HasOne(d => d.User).WithMany(p => p.CompanyMemberships)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CompanyMemberships_Users");
        });

        modelBuilder.Entity<CompanyMembershipDetail>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("CompanyMembershipDetails");

            entity.Property(e => e.DepartmentName).HasMaxLength(100);
            entity.Property(e => e.Email).HasMaxLength(256);
            entity.Property(e => e.FullName).HasMaxLength(100);
            entity.Property(e => e.Role).HasMaxLength(30);
        });

        modelBuilder.Entity<Department>(entity =>
        {
            entity.HasKey(e => e.DepartmentId).HasName("PK__Departme__B2079BEDEABEDDA5");

            entity.HasIndex(e => new { e.CompanyId, e.DepartmentName }, "UQ_Departments_Company_Department").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.DepartmentName).HasMaxLength(100);
            entity.Property(e => e.Description).HasMaxLength(300);
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Company).WithMany(p => p.Departments)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Departments_Companies");
        });

        modelBuilder.Entity<Notification>(entity =>
        {
            entity.HasKey(e => e.NotificationId).HasName("PK__Notifica__20CF2E1240193C5E");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Message).HasMaxLength(500);
            entity.Property(e => e.NotificationType).HasMaxLength(50);

            entity.HasOne(d => d.Ticket).WithMany(p => p.Notifications)
                .HasForeignKey(d => d.TicketId)
                .HasConstraintName("FK_Notifications_Tickets");

            entity.HasOne(d => d.User).WithMany(p => p.Notifications)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Notifications_Users");
        });

        modelBuilder.Entity<SlaPolicy>(entity =>
        {
            entity.HasKey(e => e.SlaPolicyId).HasName("PK__SlaPolic__44EB7D2064092503");

            entity.HasIndex(e => new { e.CompanyId, e.PolicyName, e.Priority }, "UQ_SlaPolicies_Company_Policy_Priority").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.PolicyName).HasMaxLength(100);
            entity.Property(e => e.Priority).HasMaxLength(20);

            entity.HasOne(d => d.Company).WithMany(p => p.SlaPolicies)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SlaPolicies_Companies");
        });

        modelBuilder.Entity<Ticket>(entity =>
        {
            entity.HasKey(e => e.TicketId).HasName("PK__Tickets__712CC6073EBDA34A");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Priority)
                .HasMaxLength(20)
                .HasDefaultValue("Medium");
            entity.Property(e => e.Status)
                .HasMaxLength(30)
                .HasDefaultValue("Open");
            entity.Property(e => e.Title).HasMaxLength(200);

            entity.HasOne(d => d.AssignedAgent).WithMany(p => p.TicketAssignedAgents)
                .HasForeignKey(d => d.AssignedAgentId)
                .HasConstraintName("FK_Tickets_AssignedAgent_Users");

            entity.HasOne(d => d.Category).WithMany(p => p.Tickets)
                .HasForeignKey(d => d.CategoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tickets_Categories");

            entity.HasOne(d => d.Company).WithMany(p => p.Tickets)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tickets_Companies");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.TicketCreatedByUsers)
                .HasForeignKey(d => d.CreatedByUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tickets_CreatedBy_Users");
        });

        modelBuilder.Entity<TicketAssignment>(entity =>
        {
            entity.HasKey(e => e.AssignmentId).HasName("PK__TicketAs__32499E77B821DF59");

            entity.Property(e => e.AssignedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Remarks).HasMaxLength(300);

            entity.HasOne(d => d.AssignedByUser).WithMany(p => p.TicketAssignmentAssignedByUsers)
                .HasForeignKey(d => d.AssignedByUserId)
                .HasConstraintName("FK_TicketAssignments_AssignedBy_Users");

            entity.HasOne(d => d.AssignedToUser).WithMany(p => p.TicketAssignmentAssignedToUsers)
                .HasForeignKey(d => d.AssignedToUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TicketAssignments_AssignedTo_Users");

            entity.HasOne(d => d.Ticket).WithMany(p => p.TicketAssignments)
                .HasForeignKey(d => d.TicketId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TicketAssignments_Tickets");
        });

        modelBuilder.Entity<TicketAttachment>(entity =>
        {
            entity.HasKey(e => e.AttachmentId).HasName("PK__TicketAt__442C64BE16CF5AEB");

            entity.Property(e => e.ContentType).HasMaxLength(100);
            entity.Property(e => e.FilePath).HasMaxLength(500);
            entity.Property(e => e.OriginalFileName).HasMaxLength(255);
            entity.Property(e => e.StoredFileName).HasMaxLength(255);
            entity.Property(e => e.UploadedAt).HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.Ticket).WithMany(p => p.TicketAttachments)
                .HasForeignKey(d => d.TicketId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TicketAttachments_Tickets");

            entity.HasOne(d => d.UploadedByUser).WithMany(p => p.TicketAttachments)
                .HasForeignKey(d => d.UploadedByUserId)
                .HasConstraintName("FK_TicketAttachments_Users");
        });

        modelBuilder.Entity<TicketComment>(entity =>
        {
            entity.HasKey(e => e.CommentId).HasName("PK__TicketCo__C3B4DFCA7A1A3E12");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.Ticket).WithMany(p => p.TicketComments)
                .HasForeignKey(d => d.TicketId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TicketComments_Tickets");

            entity.HasOne(d => d.User).WithMany(p => p.TicketComments)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TicketComments_Users");
        });

        modelBuilder.Entity<TicketStatusHistory>(entity =>
        {
            entity.HasKey(e => e.HistoryId).HasName("PK__TicketSt__4D7B4ABDA268E160");

            entity.ToTable("TicketStatusHistory");

            entity.Property(e => e.ChangedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.NewStatus).HasMaxLength(30);
            entity.Property(e => e.OldStatus).HasMaxLength(30);
            entity.Property(e => e.Remarks).HasMaxLength(500);

            entity.HasOne(d => d.ChangedByUser).WithMany(p => p.TicketStatusHistories)
                .HasForeignKey(d => d.ChangedByUserId)
                .HasConstraintName("FK_TicketStatusHistory_Users");

            entity.HasOne(d => d.Ticket).WithMany(p => p.TicketStatusHistories)
                .HasForeignKey(d => d.TicketId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TicketStatusHistory_Tickets");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__Users__1788CC4C003EB437");

            entity.HasIndex(e => e.Email, "UQ_Users_Email").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())", "DF_Users_CreatedAt");
            entity.Property(e => e.Email).HasMaxLength(256);
            entity.Property(e => e.FullName).HasMaxLength(100);
            entity.Property(e => e.IsActive).HasDefaultValue(true, "DF_Users_IsActive");
            entity.Property(e => e.PasswordHash).HasMaxLength(500);
            entity.Property(e => e.ProfileImagePath).HasMaxLength(500);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
