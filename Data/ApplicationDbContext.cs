using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using TP1.Models;

namespace TP1.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Movie> Movies { get; set; }

        public DbSet<Genre> Genres { get; set; }

        public DbSet<Customer> Customers { get; set; }

        public DbSet<MembershipType> MembershipTypes { get; set; }

        public DbSet<AuditLog> AuditLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // =========================
            // Relation Movie -> Genre
            // =========================

            modelBuilder.Entity<Movie>()
                .HasOne(m => m.Genre)
                .WithMany(g => g.Movies)
                .HasForeignKey(m => m.GenreId)
                .OnDelete(DeleteBehavior.SetNull);

            // =========================
            // Relation Customer -> MembershipType
            // =========================

            modelBuilder.Entity<Customer>()
                .HasOne(c => c.MembershipType)
                .WithMany(m => m.Customers)
                .HasForeignKey(c => c.MembershipTypeId);

            // =========================
            // MANY TO MANY
            // Customer <-> Movie
            // =========================

            modelBuilder.Entity<Customer>()
                .HasMany(c => c.Movies)
                .WithMany(m => m.Customers)
                .UsingEntity(j => j.ToTable("CustomerMovies"));

            // =========================
            // SEED DATA
            // =========================

            try
            {
                string jsonPath = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "Movies.json"
                );

                if (File.Exists(jsonPath))
                {
                    string jsonContent = File.ReadAllText(jsonPath);

                    List<Movie>? movies =
                        JsonSerializer.Deserialize<List<Movie>>(jsonContent);

                    if (movies != null)
                    {
                        foreach (Movie movie in movies)
                        {
                            modelBuilder.Entity<Movie>()
                                .HasData(movie);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur seed data : {ex.Message}");
            }
        }
    }
}