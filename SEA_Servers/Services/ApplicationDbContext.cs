using System.Reflection.Emit;
using Microsoft.EntityFrameworkCore;
// Add this using statement for DeleteBehavior

namespace SEA_Servers.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Users> Users { get; set; } = default!;
        public DbSet<SEAServer> SEAServers { get; set; } = default!;

        public DbSet<Director> Directors { get; set; }
        public DbSet<Section> Sections { get; set; }
        public DbSet<SectionDelegate> SectionDelegates { get; set; }
        public DbSet<Department> Departments { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Configure Users table
            builder.Entity<Users>(entity =>
            {
                entity.Property(e => e.UserEmail)
                      .IsRequired()
                      .HasMaxLength(256);

                entity.Property(e => e.FullName)
                      .HasMaxLength(256);

                entity.Property(e => e.PhotoSource)
                      .HasMaxLength(50);
            });

            // --- Relationships ---


            builder.Entity<Director>()
                .HasOne(d => d.Department)
                .WithMany(dept => dept.Directors)
                .HasForeignKey(d => d.DeptCode)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Section>()
                .HasOne(s => s.Director)
                .WithMany(d => d.Sections)
                .HasForeignKey(s => s.DirId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<SectionDelegate>()
                .HasOne(sd => sd.Section)
                .WithMany(s => s.SectionDelegates)
                .HasForeignKey(sd => sd.SectionId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<SEAServer>()
                .HasOne(s => s.Section)
                .WithMany(sec => sec.SEAServers)
                .HasForeignKey(s => s.SectionId)
                .OnDelete(DeleteBehavior.SetNull); // Or Restrict if you prefer

            builder.Entity<SEAServer>()
                .HasOne(s => s.CreatedByUser)
                .WithMany()
                .HasForeignKey(s => s.CreatedByUserId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.Entity<SEAServer>()
                .HasOne(s => s.ModifiedByUser)
                .WithMany()
                .HasForeignKey(s => s.ModifiedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}