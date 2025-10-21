using System.Collections.Generic;
using System.Reflection.Emit;

namespace BloodConnect.Models
{
    
    
        public class ApplicationDbContext : DbContext
        {
            public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
                : base(options)
            {
            }

            public DbSet<Donor> Donors { get; set; }
            public DbSet<BloodDonation> BloodDonations { get; set; }
            public DbSet<BloodInventory> BloodInventory { get; set; }
            public DbSet<Recipient> Recipients { get; set; }

            protected override void OnModelCreating(ModelBuilder modelBuilder)
            {
                base.OnModelCreating(modelBuilder);

                // Configure Donor
                modelBuilder.Entity<Donor>()
                    .HasIndex(d => d.Email)
                    .IsUnique();

                // Configure BloodDonation
                modelBuilder.Entity<BloodDonation>()
                    .HasOne(bd => bd.Donor)
                    .WithMany(d => d.BloodDonations)
                    .HasForeignKey(bd => bd.DonorID)
                    .OnDelete(DeleteBehavior.Cascade);

                // Configure decimal precision
                modelBuilder.Entity<BloodDonation>()
                    .Property(bd => bd.Quantity)
                    .HasColumnType("decimal(5,2)");

                modelBuilder.Entity<BloodInventory>()
                    .Property(bi => bi.Quantity)
                    .HasColumnType("decimal(5,2)");

                modelBuilder.Entity<Recipient>()
                    .Property(r => r.QuantityRequired)
                    .HasColumnType("decimal(5,2)");
            }
        }
    }




