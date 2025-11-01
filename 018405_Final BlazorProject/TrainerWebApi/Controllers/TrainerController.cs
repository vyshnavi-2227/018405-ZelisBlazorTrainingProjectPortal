using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TrainerLibrary.Models;
using TrainerLibrary.Repos;

namespace TrainerWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TrainerController : ControllerBase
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
        [HttpGet("{trainerId}")]

        public async Task<ActionResult> Get(int trainerId)

        {

            try

            {

                Trainer trainer = await trainerRepo.GetTrainerByIdAsync(trainerId);

                return Ok(trainer);

            }

            catch (TrainerException ex)

            {

                return NotFound(ex.Message);

            }

        }
        [HttpGet("ByType/{type}")]

        public async Task<ActionResult> GetByType(string type)
        {

            try
            {

                List<Trainer> trainers = await trainerRepo.GetTrainerByTypeAsync(type);
                return Ok(trainers);

            }
            catch (TrainerException ex)
            {
                return NotFound(ex.Message);
            }


        }
        [HttpPost("{token}")]

        public async Task<ActionResult> Post(string token, Trainer trainer)

        {

            try

            {

                await trainerRepo.AddTrainerAsync(trainer);
                HttpClient client = new HttpClient()
                {
                    BaseAddress = new Uri("http://localhost:5133/api/Training/")
                };

                client.PostAsJsonAsync("Trainer", new { trainer.TrainerId });
                client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
                return Created($"api/trainer/{trainer.TrainerId}", trainer);

            }

            catch (TrainerException ex)

            {

                return BadRequest(ex.Message);

            }

        }
        [HttpPut("{trainerId}")]

        public async Task<ActionResult> Put(int trainerId, Trainer trainer)

        {

            try

            {

                await trainerRepo.UpdateTrainerAsync(trainerId, trainer);

                return Ok(trainer);

            }

            catch (TrainerException ex)

            {

                return BadRequest(ex.Message);

            }

        }
        [HttpDelete("{trainerId}")]

        public async Task<ActionResult> Delete(int trainerId)

        {

            try

            {

                await trainerRepo.DeleteTrainerAsync(trainerId);

                return Ok();

            }

            catch (TrainerException ex)

            {

                return BadRequest(ex.Message);

            }

        }

    }
}
