using Microsoft.EntityFrameworkCore;
using VideoGamesCatalogue.API.Models;

namespace VideoGamesCatalogue.API.Data;

public class VideoGameContext : DbContext
{
    public VideoGameContext(DbContextOptions<VideoGameContext> options)
        : base(options)
    {
    }

    protected VideoGameContext()
    {
    }

    public virtual DbSet<VideoGame> VideoGames { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        ConfigureVideoGameEntity(modelBuilder);
        SeedInitialData(modelBuilder);
    }

    private void ConfigureVideoGameEntity(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<VideoGame>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Title)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(e => e.Genre)
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(e => e.Description)
                .HasMaxLength(1000);
        });
    }

    private void SeedInitialData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<VideoGame>().HasData(
            new VideoGame
            {
                Id = 1,
                Title = "The Legend of Zelda: Breath of the Wild",
                Genre = "Action-Adventure",
                Description = "An open-world action-adventure game where players explore the kingdom of Hyrule."
            },
            new VideoGame
            {
                Id = 2,
                Title = "The Witcher 3: Wild Hunt",
                Genre = "RPG",
                Description = "A story-driven open world RPG set in a visually stunning fantasy universe."
            },
            new VideoGame
            {
                Id = 3,
                Title = "Red Dead Redemption 2",
                Genre = "Action-Adventure",
                Description = "An epic tale of life in America at the dawn of the modern age."
            },
            new VideoGame
            {
                Id = 4,
                Title = "Elden Ring",
                Genre = "Action RPG",
                Description = "A fantasy action-RPG adventure set within a world created by Hidetaka Miyazaki and George R.R. Martin."
            },
            new VideoGame
            {
                Id = 5,
                Title = "Cyberpunk 2077",
                Genre = "Action RPG",
                Description = "An open-world, action-adventure RPG set in the megalopolis of Night City."
            }
        );
    }
}
