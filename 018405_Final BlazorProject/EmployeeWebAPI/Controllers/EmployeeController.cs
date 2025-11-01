using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using EmployeeLibrary.Models;
using EmployeeLibrary.Repos;
using Microsoft.AspNetCore.Authorization;

namespace EmployeeWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class EmployeeController : ControllerBase
    {
        IEmployeeRepository employeeRepo;

        public EmployeeController(IEmployeeRepository repository)

        {

            employeeRepo = repository;

        }
        [HttpGet]

        public async Task<ActionResult> GetAll()

        {

            List<Employee> employees = await employeeRepo.GetAllEmployeesAsync();

            return Ok(employees);

        }
        [HttpGet("{eid}")]

        public async Task<ActionResult> Get(int eid)

        {

            try

            {

                Employee employee = await employeeRepo.GetEmployeeAsync(eid);

                return Ok(employee);

            }

            catch (EmployeeException ex)

            {

                return NotFound(ex.Message);

            }

        }
        [HttpPost("{token}")]

        public async Task<ActionResult> Post(string token,Employee employee)

        {

            try

            {

                await employeeRepo.AddEmployeeAsync(employee);
                HttpClient client = new HttpClient()
                {
                    BaseAddress = new Uri("http://localhost:5133/api/Trainee/")
                };
                client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
                client.PostAsJsonAsync("Employee", new { employee.EmpId });



                return Created($"api/employee/{employee.EmpId}", employee);

            }

            catch (EmployeeException ex)

            {

                return BadRequest(ex.Message);

            }

        }
        [HttpPut("{eid}")]

        public async Task<ActionResult> Put(int eid, Employee employee)

        {

            try

            {

                await employeeRepo.UpdateEmployeeAsync(eid, employee);

                return Ok(employee);

            }

            catch (EmployeeException ex)

            {

                return BadRequest(ex.Message);

            }

        }
        [HttpDelete("{eid}")]

        public async Task<ActionResult> Delete(int eid)

        {

            try

            {

                await employeeRepo.DeleteEmployeeAsync(eid);

                return Ok();

            }

            catch (EmployeeException ex)

            {

                return BadRequest(ex.Message);

            }

        }

    }
}
