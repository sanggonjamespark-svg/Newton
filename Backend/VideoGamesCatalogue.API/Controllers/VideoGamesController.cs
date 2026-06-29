using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using VideoGamesCatalogue.API.Data;
using VideoGamesCatalogue.API.Models;

namespace VideoGamesCatalogue.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class VideoGamesController : ControllerBase
{
    private readonly VideoGameContext _db;
    private readonly ILogger<VideoGamesController> _logger;

    public VideoGamesController(VideoGameContext context, ILogger<VideoGamesController> logger)
    {
        _db = context;
        _logger = logger;
    }

    // GET: api/VideoGames
    [HttpGet]
    public async Task<ActionResult<IEnumerable<VideoGame>>> GetVideoGames()
    {
        try
        {
            var games = await _db.VideoGames
                .OrderBy(g => g.Title)
                .ToListAsync();

            _logger.LogInformation($"Get {games.Count} video games");
            return Ok(games);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching video games");
            return StatusCode(500, "An error occurred while retrieving games");
        }
    }

    // GET: api/VideoGames/1
    [HttpGet("{id}")]
    public async Task<ActionResult<VideoGame>> GetVideoGame(int id)
    {
        if (id <= 0)
        {
            return BadRequest("Invalid game ID");
        }

        var game = await _db.VideoGames.FindAsync(id);

        if (game == null)
        {
            _logger.LogWarning($"Game with ID {id} not found");
            return NotFound($"Game with ID {id} not found");
        }

        return Ok(game);
    }

    // POST: api/VideoGames
    [HttpPost]
    public async Task<ActionResult<VideoGame>> CreateGame(VideoGame game)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        // Ensure ID is not set for new games
        game.Id = 0;
        try
        {
            _db.VideoGames.Add(game);
            await _db.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error during creating game {game.Title} {game.Genre} {game.Description}");
            throw;
        }

        _logger.LogInformation($"Created new game: Title - {game.Title}  Genre - {game.Genre} Description - {game.Description}");

        return CreatedAtAction(nameof(GetVideoGame), new { id = game.Id }, game);
    }

    // PUT: api/VideoGames/1
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateGame(int id, VideoGame game)
    {
        if (id != game.Id)
        {
            return BadRequest("ID is not match");
        }

        if (!await _db.VideoGames.AnyAsync(g => g.Id == id))
        {
            return NotFound($"Game with ID {id} not found");
        }

        _db.Entry(game).State = EntityState.Modified;

        try
        {
            await _db.SaveChangesAsync();
            _logger.LogInformation($"Updated game with ID {id}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error during updating game {id}");
            throw;
        }

        return NoContent();
    }

    // DELETE: api/VideoGames/1
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteGame(int id)
    {
        var game = await _db.VideoGames.FindAsync(id);

        if (game == null)
        {
            return NotFound($"Game with ID {id} not found");
        }
        try
        {
            _db.VideoGames.Remove(game);
            await _db.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error during deleting game {id}");
            throw;
        }

        _logger.LogInformation($"Deleted game: {game.Title} (ID: {game.Id})");

        return NoContent();
    }
}
