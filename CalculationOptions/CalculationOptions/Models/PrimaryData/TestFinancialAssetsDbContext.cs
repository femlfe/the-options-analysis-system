using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace CalculationOptions.Models.PrimaryData;

public partial class TestFinancialAssetsDbContext : DbContext
{
    public TestFinancialAssetsDbContext()
    {
    }

    public TestFinancialAssetsDbContext(DbContextOptions<TestFinancialAssetsDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Active> Actives { get; set; }

    public virtual DbSet<Option> Options { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=FORTIS_M\\SQLEXPRESS;Initial Catalog=TestFinancialAssetsDB;Integrated Security=True;Encrypt=True;Trust Server Certificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Active>(entity =>
        {
            entity.HasKey(e => e.ActiveId).HasName("PK__Active__6949E34DCCFAEE2D");

            entity.ToTable("Active");

            entity.Property(e => e.ActiveId).ValueGeneratedNever();
            entity.Property(e => e.ActiveCurrency)
                .HasMaxLength(25)
                .IsUnicode(false);
            entity.Property(e => e.ActiveStyle)
                .HasMaxLength(15)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.TypeOfActive)
                .HasMaxLength(15)
                .IsUnicode(false)
                .IsFixedLength();
        });

        modelBuilder.Entity<Option>(entity =>
        {
            entity.HasKey(e => e.OptionId).HasName("PK__Option__92C7A1FF3F2A5129");

            entity.ToTable("Option");

            entity.Property(e => e.OptionId).ValueGeneratedNever();
            entity.Property(e => e.Atmposition).HasColumnName("ATMPosition");
            entity.Property(e => e.ExpirationDate).HasColumnType("datetime");
            entity.Property(e => e.OptionCallId).HasMaxLength(25);
            entity.Property(e => e.OptionPutId).HasMaxLength(25);
            entity.Property(e => e.PredefinedIvforCall).HasColumnName("PredefinedIVForCall");
            entity.Property(e => e.PredefinedIvforPut).HasColumnName("PredefinedIVForPut");

            entity.HasOne(d => d.Active).WithMany(p => p.Options)
                .HasForeignKey(d => d.ActiveId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Option_Active");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
