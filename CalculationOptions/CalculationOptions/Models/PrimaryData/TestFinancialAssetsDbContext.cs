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
        => optionsBuilder.UseSqlServer("Data Source=FORTIS_M\\SQLEXPRESS;Initial Catalog=TestFinancialAssetsDB;Integrated Security=True;Trust Server Certificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Active>(entity =>
        {
            entity.HasKey(e => e.ActiveId).HasName("PK__Active__6949E34DCCFAEE2D");

            entity.Property(e => e.ActiveStyle).IsFixedLength();
            entity.Property(e => e.TypeOfActive).IsFixedLength();
        });

        modelBuilder.Entity<Option>(entity =>
        {
            entity.HasKey(e => e.OptionId).HasName("PK__Option__92C7A1FF3F2A5129");

            entity.HasOne(d => d.Active).WithMany(p => p.Options)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Option_Active");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
