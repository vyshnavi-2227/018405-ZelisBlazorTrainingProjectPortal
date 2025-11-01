using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TrainingLibrary.Models;
using TrainingLibrary.Repos;

namespace TrainingWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TrainingController : ControllerBase
    {
        ITrainingRepo trainingRepo;
        public TrainingController(ITrainingRepo repo)
        {
            trainingRepo = repo;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            List<Training> trainings = await trainingRepo.GetAllTrainingsAsync();
            return Ok(trainings);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            try
            {
                Training training = await trainingRepo.GetTrainingAsync(id);
                return Ok(training);
            }
            catch (TrainingException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpGet("ByTrainer/{trainerId}")]
        public async Task<IActionResult> GetByTrainer(int trainerId)
        {
            try
            {
                List<Training> trainings = await trainingRepo.GetAllTrainingsByTrainerAsync(trainerId);
                return Ok(trainings);
            }
            catch (TrainingException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpGet("ByTechnology/{tid}")]

        public async Task<IActionResult> GetByTechnology(int tid)
        {
            try
            {
                List<Training> trainings = await trainingRepo.GetAllTechnologiesInTrainingAsync(tid);
                return Ok(trainings);
            }
            catch (TrainingException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Post(Training training)
        {
            try
            {
                await trainingRepo.NewTrainingAsync(training);
                return Created($"/api/training/{training.TrainingId}", training);
            }
            catch (TrainingException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("Trainer")]
        public async Task<IActionResult> Post(Trainer trainer)
        {
            try
            {
                await trainingRepo.InsertTrainer(trainer);
                return Created();
            }
            catch (TrainingException ex)
            {
                return BadRequest(ex.Message);
            }

        }

        [HttpPost("Technology")]
        public async Task<IActionResult> Post(Technology technology)
        {
            try
            {
                await trainingRepo.InsertTechnologies(technology);
                return Created();
            }
            catch (TrainingException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, Training training)
        {
            try
            {
                await trainingRepo.UpdateTrainingAsync(id, training);
                return Ok(training);
            }
            catch (TrainingException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await trainingRepo.DeleteTrainingAsync(id);
                return Ok("Deleted Successfully");
            }
            catch (TrainingException ex)
            {
                return BadRequest(ex.Message);
            }
        }




    }
}
