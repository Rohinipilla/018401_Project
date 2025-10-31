using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using ZelisTrainingLibrary.Models;
using ZelisTrainingLibrary.Repos;

namespace TrainingWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TraineeController : ControllerBase
    {
        ITraineeRepository traineeRepo;

        public TraineeController(ITraineeRepository repository)
        {
            traineeRepo = repository;
        }

        [HttpGet]
        public async Task<ActionResult> GetAll()
        {
            List<Trainee> trainees = await traineeRepo.GetAllTraineesAsync();
            return Ok(trainees);

        }

        [HttpGet("GetByTranIdEmpId/{trainingId}/{empId}")]
        public async Task<ActionResult> Get(string trainingId, string empId)
        {
            try
            {
                Trainee trainee = await traineeRepo.GetTraineeAsync(trainingId,empId);
                return Ok(trainee);
            }
            catch (TrainingException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpGet("GetByTrainingId/{trainingId}")]

        public async Task<ActionResult> GetByTrainingId(string trainingId)
        {
            try
            {
                List<Trainee> trainees = await traineeRepo.GetTraineesByTrainingIdAsync(trainingId);
                return Ok(trainees);
            }
            catch (TrainingException)
            {
                return NotFound();
            }
        }

        [HttpGet("GetByEmpId/{empId}")]
        public async Task<ActionResult> GetByEmpId(string empId)
        {
            try
            {
                List<Trainee> trainees = await traineeRepo.GetTraineesByEmpIdAsync(empId);
                return Ok(trainees);
            }
            catch (TrainingException)
            {
                return NotFound();
            }
        }

        [HttpGet("GetByStatus/{status}")]
        public async Task<ActionResult> GetByStatus(string status)
        {
            try
            {
                List<Trainee> trainees = await traineeRepo.GetTraineesByStatusAsync(status);
                return Ok(trainees);
            }
            catch (TrainingException)
            {
                return NotFound();
            }
        }

        [HttpPost]
        public async Task<ActionResult> Insert(Trainee trainee)
        {
            try
            {
                await traineeRepo.AddTraineeAsync(trainee);
                return Ok(trainee);
            }
            catch (TrainingException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("Employee")]
        public async Task<ActionResult> InsertEmp(Employee employee)
        {
            try
            {
                await traineeRepo.AddEmployee(employee);
                return Created();
            }
            catch(TrainingException ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPut("{trainingId}/{empId}")]
        public ActionResult Update(string trainingId, string empId, Trainee trainee)
        {
            try
            {
                traineeRepo.UpdateTraineeStatusAsync(trainingId,empId, trainee);
                return Ok(trainee);
            }
            catch (TrainingException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{trainingId}/{empId}")]
        
        public ActionResult Delete(string trainingId, string empId)
        {
            try
            {
                traineeRepo.DeleteTraineeAsync(trainingId,empId);
                return Ok();
            }
            catch (TrainingException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}

