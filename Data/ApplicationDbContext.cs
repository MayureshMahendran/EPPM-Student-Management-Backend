using ERPM_Backend.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ERPM_Backend.Data
{
    // Inherit from IdentityDbContext so Identity schemas are created and managed
    public class ApplicationDbContext : IdentityDbContext<User, IdentityRole<Guid>, Guid>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }

        public DbSet<StudentProfile> StudentProfiles { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }
        public DbSet<Courses> Courses { get; set; }
        public DbSet<Class> Classes { get; set; }
        public DbSet<Session> Sessions { get; set; }
        public DbSet<Attendance> Attendances { get; set; }
        public DbSet<Models.TuteTopic> TuteTopics { get; set; }
        public DbSet<Models.Tute> Tutes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure User - Email unique via Identity options is preferred, but enforce here as well
            modelBuilder.Entity<User>(b =>
            {
                b.HasIndex(u => u.Email).IsUnique();
            });

            // Courses -> Classes (one-to-many)
            modelBuilder.Entity<Courses>(b =>
            {
                b.HasKey(c => c.CourseId);
                b.Property(c => c.CourseName).IsRequired().HasMaxLength(200);
                b.HasMany(c => c.Classes)
                    .WithOne(cl => cl.Course)
                    .HasForeignKey(cl => cl.CourseId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Class -> Sessions (one-to-many)
            modelBuilder.Entity<Class>(b =>
            {
                b.HasKey(c => c.ClassId);
                b.Property(c => c.ClassName).IsRequired().HasMaxLength(200);
                b.HasMany(c => c.Sessions)
                    .WithOne(s => s.Class)
                    .HasForeignKey(s => s.ClassId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Session>(b =>
            {
                b.HasKey(s => s.SessionId);
                b.Property(s => s.SessionName).IsRequired().HasMaxLength(200);
            });

            // TuteTopic -> Tutes (one-to-many)
            modelBuilder.Entity<Models.TuteTopic>(b =>
            {
                b.HasKey(t => t.TuteTopicId);
                b.Property(t => t.Name).IsRequired().HasMaxLength(200);
                b.HasMany(t => t.Tutes)
                    .WithOne(u => u.TuteTopic)
                    .HasForeignKey(u => u.TuteTopicId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Models.Tute>(b =>
            {
                b.HasKey(t => t.TuteId);
                b.Property(t => t.Name).IsRequired().HasMaxLength(300);
                // store enum as string in database
                b.Property(t => t.Type)
                    .HasConversion<string>()
                    .HasMaxLength(100);
                b.Property(t => t.Source).HasMaxLength(1000);
            });

            // StudentProfile configuration
            modelBuilder.Entity<StudentProfile>(b =>
            {
                b.HasKey(s => s.UserId);

                b.Property(s => s.StudentId).IsRequired().HasMaxLength(50);

                b.HasIndex(s => s.StudentId).IsUnique();

                b.HasOne(s => s.User)
                    .WithOne()
                    .HasForeignKey<StudentProfile>(s => s.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Attendance configuration - explicitly configure both relationships to User
            modelBuilder.Entity<Attendance>(b =>
            {
                b.HasKey(a => a.AttendanceId);

                // Attendance belongs to a student user
                b.HasOne(a => a.User)
                    .WithMany()
                    .HasForeignKey(a => a.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

                // Who marked the attendance (admin)
                b.HasOne(a => a.MarkedByUser)
                    .WithMany()
                    .HasForeignKey(a => a.MarkedBy)
                    .OnDelete(DeleteBehavior.Restrict);

                // Session relationship
                b.HasOne(a => a.Session)
                    .WithMany()
                    .HasForeignKey(a => a.SessionId)
                    .OnDelete(DeleteBehavior.Cascade);

                // save the enum as string in the database
                b.Property(a => a.Status)
                    .HasConversion<string>()
                    .IsRequired();
            });

            // ------------------- Indexing ---------------------------

            // User -> firstname & lastname
            modelBuilder.Entity<User>(b =>
            {
                b.HasIndex(u => new { u.FirstName, u.LastName })
                 .HasDatabaseName("IX_Users_FirstName_LastName");
            });
        }
    }
}
