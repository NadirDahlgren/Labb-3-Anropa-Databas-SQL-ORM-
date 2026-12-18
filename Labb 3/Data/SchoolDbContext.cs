using System;
using System.Collections.Generic;
using Labb_3.Models;
using Microsoft.EntityFrameworkCore;

namespace Labb_3.Data;

public partial class SchoolDbContext : DbContext
{
    public SchoolDbContext()
    {
    }

    public SchoolDbContext(DbContextOptions<SchoolDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Betyg> Betygs { get; set; }

    public virtual DbSet<Betygsskala> Betygsskalas { get; set; }

    public virtual DbSet<Klass> Klasses { get; set; }

    public virtual DbSet<Kur> Kurs { get; set; }

    public virtual DbSet<Personal> Personals { get; set; }

    public virtual DbSet<Student> Students { get; set; }

    public virtual DbSet<Yrke> Yrkes { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=DAHLGREN;Database=LabTwoSchoolDB;Integrated Security=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Betyg>(entity =>
        {
            entity.HasKey(e => e.BetygId).HasName("PK__Betyg__E90ED0487B14ED10");

            entity.ToTable("Betyg");

            entity.Property(e => e.BetygId).HasColumnName("BetygID");
            entity.Property(e => e.BetygsskalaId).HasColumnName("BetygsskalaID");
            entity.Property(e => e.KursId).HasColumnName("KursID");
            entity.Property(e => e.PersonalId).HasColumnName("PersonalID");
            entity.Property(e => e.StudentId).HasColumnName("StudentID");

            entity.HasOne(d => d.Betygsskala).WithMany(p => p.Betygs)
                .HasForeignKey(d => d.BetygsskalaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Betyg_Betygsskala");

            entity.HasOne(d => d.Kurs).WithMany(p => p.Betygs)
                .HasForeignKey(d => d.KursId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Betyg_Kurs");

            entity.HasOne(d => d.Personal).WithMany(p => p.Betygs)
                .HasForeignKey(d => d.PersonalId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Betyg_Personal");

            entity.HasOne(d => d.Student).WithMany(p => p.Betygs)
                .HasForeignKey(d => d.StudentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Betyg_Student");
        });

        modelBuilder.Entity<Betygsskala>(entity =>
        {
            entity.HasKey(e => e.BetygsskalaId).HasName("PK__Betygssk__2C1533473A94D12F");

            entity.ToTable("Betygsskala");

            entity.HasIndex(e => e.Namn, "UQ__Betygssk__737584FD3DC5666E").IsUnique();

            entity.Property(e => e.BetygsskalaId).HasColumnName("BetygsskalaID");
            entity.Property(e => e.Namn).HasMaxLength(1);
        });

        modelBuilder.Entity<Klass>(entity =>
        {
            entity.HasKey(e => e.KlassId).HasName("PK__Klass__CF47A60D7D51DD80");

            entity.ToTable("Klass");

            entity.HasIndex(e => e.Namn, "UQ__Klass__737584FDEB7B6ED2").IsUnique();

            entity.Property(e => e.KlassId).HasColumnName("KlassID");
            entity.Property(e => e.Namn).HasMaxLength(20);
            entity.Property(e => e.PersonalId).HasColumnName("PersonalID");

            entity.HasOne(d => d.Personal).WithMany(p => p.Klasses)
                .HasForeignKey(d => d.PersonalId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Klass_Personal");
        });

        modelBuilder.Entity<Kur>(entity =>
        {
            entity.HasKey(e => e.KursId).HasName("PK__Kurs__BCCFFF3B152DE1CF");

            entity.HasIndex(e => e.Namn, "UQ__Kurs__737584FD4A76F362").IsUnique();

            entity.Property(e => e.KursId).HasColumnName("KursID");
            entity.Property(e => e.Namn)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Personal>(entity =>
        {
            entity.HasKey(e => e.PersonalId).HasName("PK__Personal__28343713BD90F110");

            entity.ToTable("Personal");

            entity.HasIndex(e => e.Personnummer, "UQ__Personal__245B03C1CEA1C922").IsUnique();

            entity.Property(e => e.PersonalId).HasColumnName("PersonalID");
            entity.Property(e => e.Adress).HasMaxLength(100);
            entity.Property(e => e.Efternamn).HasMaxLength(50);
            entity.Property(e => e.Fornamn).HasMaxLength(50);
            entity.Property(e => e.Personnummer).HasMaxLength(20);
            entity.Property(e => e.Telefonnummer).HasMaxLength(30);
            entity.Property(e => e.YrkeId).HasColumnName("YrkeID");

            entity.HasOne(d => d.Yrke).WithMany(p => p.Personals)
                .HasForeignKey(d => d.YrkeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Personal_Yrke");
        });

        modelBuilder.Entity<Student>(entity =>
        {
            entity.HasKey(e => e.StudentId).HasName("PK__Student__32C52A7983F10E90");

            entity.ToTable("Student");

            entity.HasIndex(e => e.Personnummer, "UQ__Student__245B03C154CEC7E5").IsUnique();

            entity.Property(e => e.StudentId).HasColumnName("StudentID");
            entity.Property(e => e.Adress).HasMaxLength(75);
            entity.Property(e => e.Efternamn).HasMaxLength(50);
            entity.Property(e => e.Fornamn).HasMaxLength(50);
            entity.Property(e => e.KlassId).HasColumnName("KlassID");
            entity.Property(e => e.Personnummer).HasMaxLength(20);
            entity.Property(e => e.Telefonnummer).HasMaxLength(35);

            entity.HasOne(d => d.Klass).WithMany(p => p.Students)
                .HasForeignKey(d => d.KlassId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Student_Klass");
        });

        modelBuilder.Entity<Yrke>(entity =>
        {
            entity.HasKey(e => e.YrkeId).HasName("PK__Yrke__56D5369FFBDDF359");

            entity.ToTable("Yrke");

            entity.HasIndex(e => e.Namn, "UQ__Yrke__737584FD32A7AFC9").IsUnique();

            entity.Property(e => e.YrkeId).HasColumnName("YrkeID");
            entity.Property(e => e.Namn).HasMaxLength(50);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
