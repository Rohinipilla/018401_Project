using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ZelisTrainingLibrary.Models;
using ZelisTrainingLibrary.Repos;

namespace TrainingWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TrainingController : ControllerBase
    {
        ITrainingRepository trainingRepo;
      
        public TrainingController(ITrainingRepository repository)
        {
            trainingRepo = repository;
        }

        [HttpGet]
        public async Task<ActionResult> GetAll()
        {
            List<Training> trainings = await trainingRepo.GetAllTrainingsAsync();
            return Ok(trainings);

        }

        [HttpGet("GetByTrainingId/{trainingId}")]
        public async Task<ActionResult> GetByTrainingId(string trainingId)
        {
            try
            {
                Training training = await trainingRepo.GetTrainingByIdAsync(trainingId);
                return Ok(training);
            }
            catch (TrainingException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpGet("GetByTrainerId/{trainerId}")]

        public async Task<ActionResult> GetByTrainerId(string trainerId)
        {
            try
            {
                List<Training> trainings = await trainingRepo.GetTrainingsByTrainerIdAsync(trainerId);
                return Ok(trainings);
            }
            catch (TrainingException)
            {
                return NotFound();
            }
        }

        [HttpGet("GetByTechId/{techId}")]
        public async Task<ActionResult> GetByTechId(string techId)
        {
            try
            {
                List<Training> trainings = await trainingRepo.GetTrainingsByTechnologyIdAsync(techId);
                return Ok(trainings);
            }
            catch (TrainingException)
            {
                return NotFound();
            }
        }

        [HttpPost]
        public async Task<ActionResult> Insert(Training training)
        {
            try
            {
                await trainingRepo.AddTrainingAsync(training);
                return Ok(training);
            }
            catch (TrainingException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("Technology")]
        public async Task<ActionResult> InsertTechnology(Technology technology)
        {
            try
            {
                await trainingRepo.AddTechnologyAsync(technology);
                return Ok(technology);
            }
            catch (TrainingException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("Trainer")]
        public async Task<ActionResult> InsertTrainer(Trainer trainer)
        {
            try
            {
                await trainingRepo.AddTrainerAsync(trainer);
                return Ok(trainer);
            }
            catch (TrainingException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("ByTrainingId/{trainingId}")]
        public ActionResult Update(string trainingId, Training training)
        {
            try
            {
                trainingRepo.UpdateTrainingAsync(trainingId, training);
                return Ok(training);
            }
            catch (TrainingException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("GetByTrainingId/{trainingId}")]
       
        public ActionResult Delete(string trainingId)
        {
            try
            {
                trainingRepo.DeleteTrainingAsync(trainingId);
                return Ok();
            }
            catch (TrainingException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}

