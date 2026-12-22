
using Microsoft.EntityFrameworkCore;
using Project.Domain.Entities;
using Project.Domain.Enums;

namespace Project.Infrastructure.Persistence;

public class ProjectDbContext : DbContext
{
    public ProjectDbContext(DbContextOptions<ProjectDbContext> options)
        : base(options)
    {
    }

    public DbSet<VideoModel> Videos => Set<VideoModel>();

    public DbSet<ProcessingJobModel> ProcessingJobs =>
        Set<ProcessingJobModel>();

    public DbSet<EventModel> Events => Set<EventModel>();

    public DbSet<ObservationModel> Observations =>
        Set<ObservationModel>();

    public DbSet<VlmAnalysisModel> VlmAnalyses =>
        Set<VlmAnalysisModel>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Video -> Processing Jobs (one-to-many)
        modelBuilder.Entity<ProcessingJobModel>()
            .HasOne(job => job.Video)
            .WithMany(video => video.ProcessingJobs)
            .HasForeignKey(job => job.VideoId)
            .OnDelete(DeleteBehavior.NoAction);

        // Video -> Events (one-to-many)
        modelBuilder.Entity<EventModel>()
            .HasOne(e => e.Video)
            .WithMany()
            .HasForeignKey(e => e.VideoId)
            .OnDelete(DeleteBehavior.NoAction);

        // Video -> Observations (one-to-many)
        modelBuilder.Entity<ObservationModel>()
            .HasOne(o => o.Video)
            .WithMany()
            .HasForeignKey(o => o.VideoId)
            .OnDelete(DeleteBehavior.NoAction);

        // Processing Job -> Events (one-to-many)
        modelBuilder.Entity<EventModel>()
            .HasOne(e => e.ProcessingJob)
            .WithMany(job => job.Events)
            .HasForeignKey(e => e.ProcessingJobId)
            .OnDelete(DeleteBehavior.NoAction);

        // Processing Job -> Observations (one-to-many)
        modelBuilder.Entity<ObservationModel>()
            .HasOne(o => o.ProcessingJob)
            .WithMany(job => job.Observations)
            .HasForeignKey(o => o.ProcessingJobId)
            .OnDelete(DeleteBehavior.NoAction);

        // Event -> VLM Analysis (one-to-one)
        modelBuilder.Entity<VlmAnalysisModel>()
            .HasOne(vlm => vlm.Event)
            .WithOne(e => e.VlmAnalysis)
            .HasForeignKey<VlmAnalysisModel>(vlm => vlm.EventId)
            .OnDelete(DeleteBehavior.NoAction);

        // Store enums as readable strings in SQL Server.
        modelBuilder.Entity<ProcessingJobModel>()
            .Property(job => job.Status)
            .HasConversion<string>();

        modelBuilder.Entity<EventModel>()
            .Property(e => e.Priority)
            .HasConversion<string>();

        modelBuilder.Entity<VlmAnalysisModel>()
            .Property(vlm => vlm.Status)
            .HasConversion<string>();

        // Useful indexes for common queries.
        modelBuilder.Entity<EventModel>()
            .HasIndex(e => new { e.VideoId, e.TimestampSeconds });

        modelBuilder.Entity<EventModel>()
            .HasIndex(e => e.ProcessingJobId);

        modelBuilder.Entity<ObservationModel>()
            .HasIndex(o => new { o.VideoId, o.FrameId });

        modelBuilder.Entity<ProcessingJobModel>()
            .HasIndex(job => new { job.VideoId, job.CreatedAt });

        // A single VLM analysis record per event.
        modelBuilder.Entity<VlmAnalysisModel>()
            .HasIndex(vlm => vlm.EventId)
            .IsUnique();
    }
}
