using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using OnlineCourse.Models;

namespace OnlineCourse.Data
{
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Course> Courses { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }
        public DbSet<Contact> Contacts { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // User → many Enrollments
            builder.Entity<Enrollment>()
                .HasOne(e => e.User)
                .WithMany(u => u.Enrollments)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Course → many Enrollments
            builder.Entity<Enrollment>()
                .HasOne(e => e.Course)
                .WithMany(c => c.Enrollments)
                .HasForeignKey(e => e.CourseId)
                .OnDelete(DeleteBehavior.Cascade);

            // Category → many Courses
            builder.Entity<Course>()
                .HasOne(c => c.Category)
                .WithMany(cat => cat.Courses)
                .HasForeignKey(c => c.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            // Price precision
            builder.Entity<Course>()
                .Property(c => c.Price)
                .HasPrecision(10, 2);

            // Unique enrollment (one user can enroll in a course only once)
            builder.Entity<Enrollment>()
                .HasIndex(e => new { e.UserId, e.CourseId })
                .IsUnique();

            // Seed: Categories
            builder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Web Development", Icon = "bi-code-slash" },
                new Category { Id = 2, Name = "Data Science", Icon = "bi-bar-chart-fill" },
                new Category { Id = 3, Name = "Mobile Development", Icon = "bi-phone-fill" },
                new Category { Id = 4, Name = "Design", Icon = "bi-palette-fill" },
                new Category { Id = 5, Name = "Business", Icon = "bi-briefcase-fill" }
            );

            // Seed: Sample Courses
            builder.Entity<Course>().HasData(
                new Course
                {
                    Id = 1,
                    Title = "ASP.NET Core MVC Masterclass",
                    Description = "Complete ASP.NET Core MVC course. From beginners to advanced.",
                    ShortDescription = "Learn full-stack web development",
                    Instructor = "Ali Hassan",
                    Duration = "12 hours",
                    Price = 0,
                    IsFeatured = true,
                    IsActive = true,
                    CategoryId = 1,
                    CreatedAt = DateTime.Now
                },
                new Course
                {
                    Id = 2,
                    Title = "Python for Data Science",
                    Description = "Complete journey of Python, Pandas, NumPy and Machine Learning.",
                    ShortDescription = "Step into the world of data science",
                    Instructor = "Sara Khan",
                    Duration = "15 hours",
                    Price = 999,
                    IsFeatured = true,
                    IsActive = true,
                    CategoryId = 2,
                    CreatedAt = DateTime.Now
                },
                new Course
                {
                    Id = 3,
                    Title = "Flutter App Development",
                    Description = "Build apps for both Android and iOS with Flutter.",
                    ShortDescription = "Build cross-platform mobile apps",
                    Instructor = "Usman Malik",
                    Duration = "10 hours",
                    Price = 799,
                    IsFeatured = false,
                    IsActive = true,
                    CategoryId = 3,
                    CreatedAt = DateTime.Now
                }
            );
        }
    }
}