using Microsoft.EntityFrameworkCore;

namespace VehiclesManagement.Data.Models;

public partial class VehiclesManagementContext : DbContext
{
    public VehiclesManagementContext()
    {
    }

    public VehiclesManagementContext(DbContextOptions<VehiclesManagementContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Person> Persons { get; set; }

    public virtual DbSet<Vehicle> Vehicles { get; set; }

    public virtual DbSet<VehicleType> VehicleTypes { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=DESKTOP-ZODIAC;Database=VehiclesManagement;User ID=sa;Password=123456;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Person>(entity =>
        {
            entity.HasKey(e => e.PersonId).HasName("PK__Persons__AA2FFBE5783122DA");

            entity.Property(e => e.PersonId).ValueGeneratedNever();
            entity.Property(e => e.PersonName).HasMaxLength(100);
        });

        modelBuilder.Entity<Vehicle>(entity =>
        {
            entity.HasKey(e => e.VehicleId).HasName("PK__Vehicles__476B549280026AAF");

            entity.Property(e => e.VehicleId).ValueGeneratedNever();
            entity.Property(e => e.VehicleLicensePlate).HasMaxLength(50);

            entity.HasOne(d => d.Person).WithMany(p => p.Vehicles)
                .HasForeignKey(d => d.PersonId)
                .HasConstraintName("FK__Vehicles__Person__4E88ABD4");

            entity.HasOne(d => d.VehicleType).WithMany(p => p.Vehicles)
                .HasForeignKey(d => d.VehicleTypeId)
                .HasConstraintName("FK__Vehicles__Vehicl__4F7CD00D");
        });

        modelBuilder.Entity<VehicleType>(entity =>
        {
            entity.HasKey(e => e.VehicleTypeId).HasName("PK__VehicleT__9F44964371CB5BEE");

            entity.Property(e => e.VehicleTypeId).ValueGeneratedNever();
            entity.Property(e => e.VehicleTypeName).HasMaxLength(50);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
