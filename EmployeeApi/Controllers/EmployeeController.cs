using EmployeeLibrary.Models;
using EmployeeLibrary.Repos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;


namespace EmployeeWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class EmployeeController : Controller
    {

        // GET: EmployeeController
        IEmployeeRepository empRepo;
        public EmployeeController(IEmployeeRepository repository)
        {
            empRepo = repository;

        }

        [HttpGet]
        public async Task<ActionResult> GetAll()
        {
            List<Employee> employees = await empRepo.GetAllEmployeesAsync();
            return Ok(employees);
        }

        [HttpGet("ByEmpId/{empId}")]
        public async Task<ActionResult> GetByEmpId(string empId)
        {
            try
            {
                Employee employee = await empRepo.GetEmployeeByIdAsync(empId);
                return Ok(employee);
            }
            catch(EmployeeException ex)
            {
                return NotFound();
            }
        }

        [HttpGet("ByDesignation/{designation}")]

        public async Task<ActionResult> GetByDesignation(string designation)
        {
            try
            {
                List<Employee> employees = await empRepo.GetEmployeesByDesignationAsync(designation);
                return Ok(employees);
            }
            catch(EmployeeException ex)
            {
                return NotFound();
            }
        }

        [HttpPost]
        public async Task<ActionResult> Insert(Employee employee)
        {
            try
            {

                await empRepo.AddEmployeeAsync(employee);
                HttpClient client = new HttpClient() { BaseAddress = new Uri("https://localhost:5220/api/Trainee/") };
                await client.PostAsJsonAsync("Employee", new { employee.EmpId });
                return Created($"api/Employee/{employee.EmpId}", employee);
            }
            catch (EmployeeException ex)
            {
                return BadRequest(ex.Message);
            }

            
        }

        [HttpPut("ByEmpId/{empId}")]
        public ActionResult Update(string empId,Employee employee)
        {
            try
            {
                empRepo.UpdateEmployeeAsync(empId, employee);
                return Ok(employee);
            }
            catch(EmployeeException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("ByEmpId/{empId}")]
        
        public ActionResult Delete(string empId)
        {
            try
            {
                empRepo.DeleteEmployeeAsync(empId);
                return Ok();
            }
            catch(EmployeeException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}

