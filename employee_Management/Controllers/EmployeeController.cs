using Microsoft.AspNetCore.Mvc;
using employee_Management.Models;
using employee_Management.Services;

namespace employee_Management.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : Controller
    {
        private readonly EmployeeService _service;

        public EmployeeController(EmployeeService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult Get() => Ok(_service.GetAll());

        [HttpPost]
        public IActionResult Post([FromBody] Employee emp)
        {
            _service.Add(emp);
            return Ok();
        }

        [HttpPut]
        public IActionResult Put([FromBody] Employee emp)
        {
            _service.Update(emp);
            return Ok();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            _service.Delete(id);
            return Ok();
        }
    }
}