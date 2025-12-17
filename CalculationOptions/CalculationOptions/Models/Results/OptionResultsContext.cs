using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace CalculationOptions.Models.Results;

public partial class OptionResultsContext : DbContext
{
    public OptionResultsContext()
    {
    }

    public OptionResultsContext(DbContextOptions<OptionResultsContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Result> Results { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=FORTIS_M\\SQLEXPRESS;Initial Catalog=OptionResults;Integrated Security=True;Encrypt=True;Trust Server Certificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Result>(entity =>
        {
            entity.HasKey(e => e.ResultId).HasName("PK__Result__9769020895ECEEC1");

            entity.ToTable("Result");

            entity.Property(e => e.FixationDate).HasColumnType("datetime");
            entity.Property(e => e.OptionId)
                .HasMaxLength(25)
                .IsUnicode(false);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
