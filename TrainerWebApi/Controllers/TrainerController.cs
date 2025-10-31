using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TrainerLibrary.Models;
using TrainerLibrary.Repos;

namespace TrainerWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TrainerController : Controller
    {

        ITrainerRepository trainerRepo;
        public TrainerController(ITrainerRepository repository)
        {
            trainerRepo = repository;
        }

        [HttpGet]
        public async Task<ActionResult> GetAll()
        {
            List<Trainer> trainers = await trainerRepo.GetAllTrainersAsync();
            return Ok(trainers);

        }

        [HttpGet("GetByTrainerId/{trainerId}")]
        public async Task<ActionResult> GetByTrainerId(string trainerId)
        {
            try
            {
                Trainer trainer = await trainerRepo.GetTrainerByIdAsync(trainerId);
                return Ok(trainer);
            }
            catch (TrainerException ex)
            {
                return NotFound();
            }
        }

        [HttpGet("ByType/{type}")]

        public async Task<ActionResult> GetByType(string type)
        {
            try
            {
                List<Trainer> technologies = await trainerRepo.GetTrainersByTypeAsync(type);
                return Ok(technologies);
            }
            catch (TrainerException)
            {
                return NotFound();
            }
        }


        [HttpPost("{token}")]
        public async Task<ActionResult> Insert(string token,Trainer trainer)
        {
            try
            {
                await trainerRepo.AddTrainerAsync(trainer);
                HttpClient client = new HttpClient() { BaseAddress = new Uri("http://localhost:5220/api/Training/") };
                client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
                await client.PostAsJsonAsync("Trainer", new { trainer.TrainerId });
                return Created($"api/Trainer/{trainer.TrainerId}", trainer);
                
            }
            catch (TrainerException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("GetByTrainerId/{trainerId}")]
        public ActionResult Update(string trainerId, Trainer trainer)
        {
            try
            {
                trainerRepo.UpdateTrainerAsync(trainerId, trainer);
                return Ok(trainer);
            }
            catch (TrainerException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("GetByTrainerId/{trainerId}")]
        
        public ActionResult Delete(string trainerId)
        {
            try
            {
                trainerRepo.DeleteTrainerAsync(trainerId);
                return Ok();
            }
            catch (TrainerException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
