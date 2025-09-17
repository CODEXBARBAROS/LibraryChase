using Microsoft.AspNetCore.Mvc;
using CrazyMusicians.Models;
using CrazyMusicians.Services;
using System.ComponentModel.DataAnnotations;

namespace CrazyMusicians.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MusiciansController : ControllerBase
    {
        private readonly IMusicianService _musicianService;

        public MusiciansController(IMusicianService musicianService)
        {
            _musicianService = musicianService;
        }

        /// <summary>
        /// Get all musicians
        /// </summary>
        [HttpGet]
        public ActionResult<List<Musician>> GetAllMusicians()
        {
            var musicians = _musicianService.GetAllMusicians();
            return Ok(musicians);
        }

        /// <summary>
        /// Get musician by ID
        /// </summary>
        [HttpGet("{id:int}")]
        public ActionResult<Musician> GetMusicianById(int id)
        {
            if (id <= 0)
            {
                return BadRequest("Invalid musician ID");
            }

            var musician = _musicianService.GetMusicianById(id);
            if (musician == null)
            {
                return NotFound($"Musician with ID {id} not found");
            }

            return Ok(musician);
        }

        /// <summary>
        /// Search musicians by name, profession, or fun fact
        /// </summary>
        [HttpGet("search")]
        public ActionResult<List<Musician>> SearchMusicians([FromQuery] string? searchTerm)
        {
            var musicians = _musicianService.SearchMusicians(searchTerm);
            return Ok(musicians);
        }

        /// <summary>
        /// Create a new musician
        /// </summary>
        [HttpPost]
        public ActionResult<Musician> CreateMusician([FromBody] CreateMusicianDto musicianDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var musician = _musicianService.CreateMusician(musicianDto);
            return CreatedAtAction(nameof(GetMusicianById), new { id = musician.Id }, musician);
        }

        /// <summary>
        /// Update a musician completely (PUT)
        /// </summary>
        [HttpPut("{id:int}")]
        public ActionResult<Musician> UpdateMusician(int id, [FromBody] UpdateMusicianDto musicianDto)
        {
            if (id <= 0)
            {
                return BadRequest("Invalid musician ID");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var musician = _musicianService.UpdateMusician(id, musicianDto);
            if (musician == null)
            {
                return NotFound($"Musician with ID {id} not found");
            }

            return Ok(musician);
        }

        /// <summary>
        /// Partially update a musician (PATCH)
        /// </summary>
        [HttpPatch("{id:int}")]
        public ActionResult<Musician> PatchMusician(int id, [FromBody] PatchMusicianDto musicianDto)
        {
            if (id <= 0)
            {
                return BadRequest("Invalid musician ID");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Check if at least one property is provided
            if (string.IsNullOrWhiteSpace(musicianDto.Name) && 
                string.IsNullOrWhiteSpace(musicianDto.Profession) && 
                string.IsNullOrWhiteSpace(musicianDto.FunFact))
            {
                return BadRequest("At least one property must be provided for update");
            }

            var musician = _musicianService.PatchMusician(id, musicianDto);
            if (musician == null)
            {
                return NotFound($"Musician with ID {id} not found");
            }

            return Ok(musician);
        }

        /// <summary>
        /// Delete a musician
        /// </summary>
        [HttpDelete("{id:int}")]
        public ActionResult DeleteMusician(int id)
        {
            if (id <= 0)
            {
                return BadRequest("Invalid musician ID");
            }

            var result = _musicianService.DeleteMusician(id);
            if (!result)
            {
                return NotFound($"Musician with ID {id} not found");
            }

            return NoContent();
        }

        /// <summary>
        /// Get musicians by profession (additional GET endpoint)
        /// </summary>
        [HttpGet("profession/{profession}")]
        public ActionResult<List<Musician>> GetMusiciansByProfession(string profession)
        {
            if (string.IsNullOrWhiteSpace(profession))
            {
                return BadRequest("Profession cannot be empty");
            }

            var musicians = _musicianService.SearchMusicians(profession);
            return Ok(musicians);
        }

        /// <summary>
        /// Get random musician (additional GET endpoint)
        /// </summary>
        [HttpGet("random")]
        public ActionResult<Musician> GetRandomMusician()
        {
            var musicians = _musicianService.GetAllMusicians();
            if (!musicians.Any())
            {
                return NotFound("No musicians available");
            }

            var random = new Random();
            var randomMusician = musicians[random.Next(musicians.Count)];
            return Ok(randomMusician);
        }
    }
}
