using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace WebApiEfCore.Models;

public partial class Demodb1Context : DbContext
{
    public Demodb1Context()
    {
    }

    public Demodb1Context(DbContextOptions<Demodb1Context> options)
        : base(options)
    {
    }

    public virtual DbSet<Employee> Employees { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)

        => optionsBuilder.UseSqlServer("Server=DESKTOP-OJC76S3;Database=demodb1;Integrated security=true;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasKey(e => e.Eid).HasName("PK__Employee__C1971B53A45A4767");

            entity.ToTable("Employee");

            entity.Property(e => e.Eid).ValueGeneratedNever();
            entity.Property(e => e.Ename)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Salary).HasColumnType("decimal(18, 0)");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
