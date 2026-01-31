using EmployeesAPI.Data;
using EmployeesAPI.Model;
using Microsoft.AspNetCore.Mvc;

namespace EmployeesAPI.Controllers
{
    [ApiController]
    [Route("api/Employees")]
    public class EmployeesController : Controller
    {
        [HttpGet("GetAllEmployees", Name = "GetAllEmployees")]
        public ActionResult<IEnumerable<Employees>> GetAllEmployees()
        {
            return Ok(AppDbContext.EmployeesList);
        }
    }
}
