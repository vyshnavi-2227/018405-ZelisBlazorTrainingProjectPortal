using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TrainingLibrary.Models;
using TrainingLibrary.Repos;

namespace TrainingWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TraineeController : ControllerBase
    {
        ITraineeRepo traineeRepo;

        public TraineeController(ITraineeRepo repo)
        {
            traineeRepo = repo;
        }

        [HttpGet]

        public async Task<IActionResult> Get()
        {
            List<Trainee> trainees = await traineeRepo.GetAllTraineesAsync();
            return Ok(trainees);
        }

        [HttpGet("{id}/{eid}")]
        public async Task<IActionResult> Get(int id, int eid)
        {
            try
            {
                Trainee trainee = await traineeRepo.GetTraineeAsync(id, eid);
                return Ok(trainee);
            }
            catch (TrainingException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpGet("status/{status}")]
        public async Task<IActionResult> GetByStatus(string status)
        {
            try
            {
                List<Trainee> trainees = await traineeRepo.GetTraineesByStatusAsync(status);
                return Ok(trainees);
            }
            catch (TrainingException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpGet("trainee/{tid}")]
        public async Task<IActionResult> GetAllTrainingByTrainee(int tid)
        {
            try
            {
                List<Trainee> trainees = await traineeRepo.GetAllTrainingByTraineeAsync(tid);
                return Ok(trainees);
            }
            catch (TrainingException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpGet("employee/{eid}")]
        public async Task<IActionResult> GetAllTraineesByEmployee(int eid)
        {
            try
            {
                List<Trainee> trainees = await traineeRepo.GetAllTraineesByEmployeeAsync(eid);
                return Ok(trainees);
            }
            catch (TrainingException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Post(Trainee trainee)
        {
            try
            {
                await traineeRepo.NewTraineeAsync(trainee);
                return Created($"/api/trainee/{trainee.TrainingId}/{trainee.EmpId}", trainee);
            }
            catch (TrainingException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("Employee")]
        public async Task<IActionResult> Post(Employee employee)
        {
            try
            {
                await traineeRepo.InsertEmployee(employee);
                return Created();
            }
            catch (TrainingException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}/{eid}")]
        public async Task<IActionResult> Put(int id, int eid, Trainee trainee)
        {
            try
            {
                await traineeRepo.UpdateTraineeAsync(id, eid, trainee);
                return Ok(trainee);
            }
            catch (TrainingException ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpDelete("{id}/{eid}")]
        public async Task<IActionResult> Delete(int id, int eid)
        {
            try
            {
                await traineeRepo.DeleteTraineeAsync(id, eid);
                return Ok("Deleted Successfully");
            }
            catch (TrainingException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        

    }
}
