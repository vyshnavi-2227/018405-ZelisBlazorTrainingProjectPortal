using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TechnologyLibrary.Models;
using TechnologyLibrary.Repos;

namespace TechnologyWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TechnologyController : ControllerBase
    {
        ITechnologyRepository technologyRepo;

        public TechnologyController(ITechnologyRepository repository)

        {

            technologyRepo = repository;

        }
        [HttpGet]

        public async Task<ActionResult> GetAll()

        {

            List<Technology> technologies = await technologyRepo.GetAllTechnologysAsync();

            return Ok(technologies);


        }
        [HttpGet("{tid}")]

        public async Task<ActionResult> Get(int tid)

        {

            try

            {

                Technology technology = await technologyRepo.GetTechnologyAsync(tid);

                return Ok(technology);

            }

            catch (TechnologyException ex)

            {

                return NotFound(ex.Message);

            }

        }
        [HttpGet("ByLevel/{level}")]
        public async Task<ActionResult> GetByLevel(string level)
        {

            try
            {

                List<Technology> technologies = await technologyRepo.GetTechnologyByLevelAsync(level);
                return Ok(technologies);

            }
            catch (TechnologyException ex)
            {
                return NotFound(ex.Message);
            }


        }
        [HttpPost("{token}")]

        public async Task<ActionResult> Post(string token,Technology technology)

        {

            try

            {

                await technologyRepo.AddTechnologyAsync(technology);
                HttpClient client = new HttpClient()
                {
                    BaseAddress = new Uri("http://localhost:5133/api/Training/") };

                   client.PostAsJsonAsync("Technology", new { technology.TechnologyId });
                client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

                return Created($"api/technology/{technology.TechnologyId}", technology);

            }

            catch (TechnologyException ex)

            {

                return BadRequest(ex.Message);

            }

        }
        [HttpPut("{tid}")]

        public async Task<ActionResult> Put(int tid, Technology technology)

        {

            try

            {

                await technologyRepo.UpdateTechnologyAsync(tid, technology);

                return Ok(technology);

            }

            catch (TechnologyException ex)

            {

                return BadRequest(ex.Message);

            }

        }
        [HttpDelete("{tid}")]

        public async Task<ActionResult> Delete(int tid)

        {

            try

            {

                await technologyRepo.DeleteTechnologyAsync(tid);

                return Ok();

            }

            catch (TechnologyException ex)

            {

                return BadRequest(ex.Message);

            }

        }

    }
}
