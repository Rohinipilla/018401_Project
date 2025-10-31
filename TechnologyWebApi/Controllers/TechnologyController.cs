using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using TechnologyLibrary.Models;
using TechnologyLibrary.Repos;

namespace TechnologyWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TechnologyController : Controller
    {

        ITechnologyRepository techRepo;
        public TechnologyController(ITechnologyRepository repository)
        {
            techRepo = repository;
        }

        [HttpGet]
        public async Task<ActionResult> GetAll()
        {
            List<Technology> technologies = await techRepo.GetAllTechnologiesAsync();
            return Ok(technologies);
           
        }

        [HttpGet("GetByTechId/{technologyId}")]
        public async Task<ActionResult> GetByTechId(string technologyId)
        {
            try
            {
                Technology technology = await techRepo.GetTechnologyByIdAsync(technologyId);
                return Ok(technology);
            }
            catch (TechnologyException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpGet("GetByLevel/{level}")]

        public async Task<ActionResult> GetByLevel(string level)
        {
            try
            {
                List<Technology> technologies = await techRepo.GetTechnologiesByLevelAsync(level);
                return Ok(technologies);
            }
            catch (TechnologyException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpGet("GetByDuration/{duration}")]
        public async Task<ActionResult> GetByDuration(int duration)
        {
            try
            {
                List<Technology> technologies = await techRepo.GetTechnologiesByDurationAsync(duration);
                return Ok(technologies);
            }
            catch(TechnologyException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpPost("{token}")]
        public async Task<ActionResult> Insert(string token,Technology technology)
        {
            try
            {
                await techRepo.AddTechnologyAsync(technology);
                HttpClient client = new HttpClient() { BaseAddress = new Uri("http://localhost:5220/api/Training/") };
                client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
                await client.PostAsJsonAsync("Technology", new { technology.TechnologyId });
                return Created($"api/Technology/{technology.TechnologyId}",technology);
            }
            catch (TechnologyException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("GetByTechId/{techId}")]
        public ActionResult Update(string techId,Technology technology)
        {
            try
            {
                techRepo.UpdateTechnologyAsync(techId, technology);
                return Ok(technology);
            }
            catch (TechnologyException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("GetByTechId/{techId}")]
        
        public ActionResult Delete(string techId)
        {
            try
            {
                techRepo.DeleteTechnologyAsync(techId);
                return Ok();
            }
            catch (TechnologyException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
