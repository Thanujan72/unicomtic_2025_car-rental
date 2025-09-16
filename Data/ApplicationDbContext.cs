using Car_Rent_System.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Car_Rent_System.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        // ✅ All DbSets — matching your models
        public DbSet<Car> Cars { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Driver> Drivers { get; set; }
        public DbSet<Owner> Owners { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<DamageReport> DamageReports { get; set; }
        public DbSet<Staff> Staff { get; set; }
        public DbSet<SubAdmin> SubAdmins { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ✅ Seed Roles
            modelBuilder.Entity<IdentityRole>().HasData(
                new IdentityRole { Id = "0", Name = "Admin", NormalizedName = "ADMIN" },
                new IdentityRole { Id = "1", Name = "SubAdmin", NormalizedName = "SUBADMIN" },
                new IdentityRole { Id = "2", Name = "Staff", NormalizedName = "STAFF" },
                new IdentityRole { Id = "3", Name = "Customer", NormalizedName = "CUSTOMER" },
                new IdentityRole { Id = "4", Name = "Driver", NormalizedName = "DRIVER" },
                new IdentityRole { Id = "5", Name = "VehicleOwner", NormalizedName = "VEHICLEOWNER" }
            );

            // ⚙️ Configure Car
            modelBuilder.Entity<Car>(entity =>
            {
                entity.HasKey(c => c.Id);

                // ✅ Car → Owner (ApplicationUser)
                entity.HasOne(c => c.Owner) // 👈 Single reference
                      .WithMany(u => u.Cars) // 👈 Collection on ApplicationUser
                      .HasForeignKey(c => c.ApplicationUserId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // ⚙️ Configure Booking
            modelBuilder.Entity<Booking>(entity =>
            {
                entity.HasKey(b => b.BookingID);

                // ✅ Booking → Customer
                entity.HasOne(b => b.Customer)
                      .WithMany(u => u.Bookings)
                      .HasForeignKey(b => b.CustomerID)
                      .OnDelete(DeleteBehavior.Restrict);

                // ✅ Booking → Car
                entity.HasOne(b => b.Car)
                      .WithMany(c => c.Bookings)
                      .HasForeignKey(b => b.CarID)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // ⚙️ Configure Driver
            modelBuilder.Entity<Driver>(entity =>
            {
                entity.HasKey(d => d.Id);

                // Relationship: Driver → ApplicationUser
                entity.HasOne(d => d.User)
                      .WithMany()
                      .HasForeignKey(d => d.UserId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // ⚙️ Configure Owner
            modelBuilder.Entity<Owner>(entity =>
            {
                entity.HasKey(o => o.Id);

                // Relationship: Owner → ApplicationUser
                entity.HasOne(o => o.User)
                      .WithMany()
                      .HasForeignKey(o => o.UserId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // ⚙️ Configure Payment
            modelBuilder.Entity<Payment>(entity =>
            {
                entity.HasKey(p => p.Id);

                // Relationship: Payment → Booking
                entity.HasOne<Booking>()
                      .WithMany()
                      .HasForeignKey(p => p.BookingId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // ⚙️ Configure DamageReport
            modelBuilder.Entity<DamageReport>(entity =>
            {
                entity.HasKey(d => d.ReportID);

                // Relationship: DamageReport → Booking
                entity.HasOne(d => d.Booking)
                      .WithMany()
                      .HasForeignKey(d => d.BookingID)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // ⚙️ Configure Staff
            modelBuilder.Entity<Staff>(entity =>
            {
                entity.HasKey(s => s.StaffID);

                // Relationship: Staff → ApplicationUser
                entity.HasOne(s => s.User)
                      .WithMany()
                      .HasForeignKey(s => s.UserID)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // ⚙️ Configure SubAdmin
            modelBuilder.Entity<SubAdmin>(entity =>
            {
                entity.HasKey(sa => sa.SubAdminID);

                // Relationship: SubAdmin → ApplicationUser
                entity.HasOne(sa => sa.User)
                      .WithMany()
                      .HasForeignKey(sa => sa.UserID)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // ❌ REMOVED: .HasData() for Cars — will be seeded at runtime in Program.cs
        }
    }
}