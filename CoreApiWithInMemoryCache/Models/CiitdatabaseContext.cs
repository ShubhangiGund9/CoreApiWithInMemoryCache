using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace CoreApiWithInMemoryCache.Models;

public partial class CiitdatabaseContext : DbContext
{
    public CiitdatabaseContext()
    {
    }

    public CiitdatabaseContext(DbContextOptions<CiitdatabaseContext> options)
        : base(options)
    {
    }

    public virtual DbSet<TblEnquiry> TblEnquiries { get; set; }

    public virtual DbSet<TblQualification> TblQualifications { get; set; }

    public virtual DbSet<TblTrianing> TblTrianings { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=LAPTOP-AP0G8SFD;Database=CIITDatabase;Trusted_Connection=True;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TblEnquiry>(entity =>
        {
            entity.HasKey(e => e.EnqId).HasName("PK__TblEnqui__5E2F9D895F840288");

            entity.ToTable("TblEnquiry");

            entity.Property(e => e.EnqId).HasColumnName("Enq_id");
            entity.Property(e => e.Birthdate).HasColumnName("birthdate");
            entity.Property(e => e.BranchId).HasColumnName("branch_id");
            entity.Property(e => e.CandidatesName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("candidates_name");
            entity.Property(e => e.EmailAddress)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("email_address");
            entity.Property(e => e.EnquiryDate).HasColumnName("enquiry_date");
            entity.Property(e => e.EnquiryFor)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("enquiry_for");
            entity.Property(e => e.Gender)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("gender");
            entity.Property(e => e.LocalAddress)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("local_address");
            entity.Property(e => e.MobileNumber)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("mobile_number");
            entity.Property(e => e.QualificationId).HasColumnName("qualification_id");
            entity.Property(e => e.Sources)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("sources");
            entity.Property(e => e.Training)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("training");

            entity.HasOne(d => d.Qualification).WithMany(p => p.TblEnquiries)
                .HasForeignKey(d => d.QualificationId)
                .HasConstraintName("fkqid");
        });

        modelBuilder.Entity<TblQualification>(entity =>
        {
            entity.HasKey(e => e.QualificationId).HasName("PK__TblQuali__D0DB39C708646967");

            entity.Property(e => e.QualificationId).HasColumnName("Qualification_id");
            entity.Property(e => e.QualificationName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Qualification_name");
        });

        modelBuilder.Entity<TblTrianing>(entity =>
        {
            entity.HasKey(e => e.TrainingId).HasName("PK__TblTrian__2F28D08FEFCAEDFA");

            entity.ToTable("TblTrianing");

            entity.Property(e => e.TrainingId).HasColumnName("training_id");
            entity.Property(e => e.TrainingName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("training_name");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
