using Microsoft.EntityFrameworkCore;
using Sis_Gest_Sali_Echip_Backend.Models;

namespace Sis_Gest_Sali_Echip_Backend.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<Teacher> Teachers { get; set; }
    public DbSet<SecretariatStaff> SecretariatStaff { get; set; }
    public DbSet<GroupLeader> GroupLeaders { get; set; }
    public DbSet<Notification> Notifications { get; set; }

    public DbSet<Resource> Resources { get; set; }
    public DbSet<Room> Rooms { get; set; }
    public DbSet<Equipment> Equipment { get; set; }
    public DbSet<Feature> Features { get; set; }
    public DbSet<RoomFeature> RoomFeatures { get; set; }

    public DbSet<Reservation> Reservations { get; set; }
    public DbSet<ExamRequest> ExamRequests { get; set; }

    public DbSet<ScheduleEntry> ScheduleEntries { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Cheie compusă pentru tabela de legătură
        modelBuilder.Entity<RoomFeature>()
            .HasKey(rf => new { rf.RoomId, rf.FeatureId });

        // Users -> roluri (1-la-1, PK = FK)
        modelBuilder.Entity<Teacher>()
            .HasKey(t => t.UserId);
        modelBuilder.Entity<User>()
            .HasOne(u => u.Teacher)
            .WithOne(t => t.User)
            .HasForeignKey<Teacher>(t => t.UserId);

        modelBuilder.Entity<SecretariatStaff>()
            .HasKey(s => s.UserId);
        modelBuilder.Entity<User>()
            .HasOne(u => u.SecretariatStaff)
            .WithOne(s => s.User)
            .HasForeignKey<SecretariatStaff>(s => s.UserId);

        modelBuilder.Entity<GroupLeader>()
            .HasKey(g => g.UserId);
        modelBuilder.Entity<User>()
            .HasOne(u => u.GroupLeader)
            .WithOne(g => g.User)
            .HasForeignKey<GroupLeader>(g => g.UserId);

        // Resource -> Room / Equipment (1-la-1, PK = FK)
        modelBuilder.Entity<Room>()
            .HasKey(r => r.ResourceId);
        modelBuilder.Entity<Resource>()
            .HasOne(r => r.Room)
            .WithOne(r => r.Resource)
            .HasForeignKey<Room>(r => r.ResourceId);

        modelBuilder.Entity<Equipment>()
            .HasKey(e => e.ResourceId);
        modelBuilder.Entity<Resource>()
            .HasOne(r => r.Equipment)
            .WithOne(e => e.Resource)
            .HasForeignKey<Equipment>(e => e.ResourceId);

        // Room <-> Feature prin RoomFeature
        modelBuilder.Entity<RoomFeature>()
            .HasOne(rf => rf.Room)
            .WithMany(r => r.RoomFeatures)
            .HasForeignKey(rf => rf.RoomId);
        modelBuilder.Entity<RoomFeature>()
            .HasOne(rf => rf.Feature)
            .WithMany(f => f.RoomFeatures)
            .HasForeignKey(rf => rf.FeatureId);

        // Notification -> User
        modelBuilder.Entity<Notification>()
            .HasOne(n => n.User)
            .WithMany(u => u.Notifications)
            .HasForeignKey(n => n.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // Reservation -> Resource, User
        modelBuilder.Entity<Reservation>()
            .HasOne(r => r.Resource)
            .WithMany(res => res.Reservations)
            .HasForeignKey(r => r.ResourceId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Reservation>()
            .HasOne(r => r.User)
            .WithMany(u => u.Reservations)
            .HasForeignKey(r => r.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        // ExamRequest -> GroupLeader, Room
        modelBuilder.Entity<ExamRequest>()
            .HasOne(e => e.GroupLeader)
            .WithMany(g => g.ExamRequests)
            .HasForeignKey(e => e.GroupLeaderUserId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<ExamRequest>()
            .HasOne(e => e.Room)
            .WithMany(r => r.ExamRequests)
            .HasForeignKey(e => e.RoomId)
            .OnDelete(DeleteBehavior.Restrict);

        // ExamRequest -> SecretariatStaff (opțional, cine a revizuit cererea)
        modelBuilder.Entity<ExamRequest>()
            .HasOne(e => e.ReviewedBy)
            .WithMany(s => s.ReviewedRequests)
            .HasForeignKey(e => e.ReviewedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        // ExamRequest <-> Reservation (1-la-1 opțional, FK în ExamRequest)
        modelBuilder.Entity<ExamRequest>()
            .HasOne(e => e.Reservation)
            .WithOne(r => r.ExamRequest)
            .HasForeignKey<ExamRequest>(e => e.ReservationId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}