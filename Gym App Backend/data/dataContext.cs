using Gym_App_Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace Gym_App_Backend.data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Gym> Gyms { get; set; }
        public DbSet<GymOwner> GymOwners { get; set; }
        public DbSet<GymMember> GymMembers { get; set; }
        public DbSet<Attendance> Attendances { get; set; }
        public DbSet<Workout> Workouts { get; set; }
        public DbSet<Exercise> Exercises { get; set; }
        public DbSet<Set> Sets { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<GymOwner>().HasKey(go => new { go.UserId, go.GymId });
            modelBuilder.Entity<GymMember>().HasKey(gm => new { gm.UserId, gm.GymId });
            modelBuilder.Entity<Attendance>().HasKey(a => new { a.UserId, a.GymId, a.Date });

            modelBuilder.Entity<User>()
            .HasMany(u => u.OwnedGyms)
            .WithOne(og => og.User)
            .HasForeignKey(u => u.UserId);

            modelBuilder.Entity<User>()
            .HasMany(u => u.GymMembers)
            .WithOne(gm => gm.User)
            .HasForeignKey(u => u.UserId);

            modelBuilder.Entity<User>()
            .HasMany(u => u.Workouts)
            .WithOne(w => w.User)
            .HasForeignKey(u => u.UserId);

            modelBuilder.Entity<Workout>()
            .HasMany(w => w.Exercises)
            .WithOne(e => e.Workout)
            .HasForeignKey(w => w.WorkoutId)
            .OnDelete(DeleteBehavior.Cascade);
            

            modelBuilder.Entity<Exercise>()
            .HasMany(e => e.Sets)
            .WithOne(s => s.Exercise)
            .HasForeignKey(e => e.ExerciseId)
            .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Gym>()
            .HasMany(g => g.Owners)
            .WithOne(o => o.Gym)
            .HasForeignKey( g=> g.GymId);

            modelBuilder.Entity<Gym>()
            .HasMany(g => g.Members)
            .WithOne(m => m.Gym)
            .HasForeignKey(g => g.GymId);

            modelBuilder.Entity<Attendance>()
            .HasOne(a => a.GymMember)
            .WithMany(gm => gm.Attendances)
            .HasForeignKey(a => new { a.UserId, a.GymId })
            .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
