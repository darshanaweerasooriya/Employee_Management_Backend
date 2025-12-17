using Microsoft.AspNetCore.Mvc;
using employee_Management.Models;
using employee_Management.Services;

namespace employee_Management.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentsController : Controller
    {
        private readonly DepartmentService _service;

        public DepartmentsController(DepartmentService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult Get() => Ok(_service.GetAll());

        [HttpPost]
        public IActionResult Post([FromBody] department dept)
        {
            _service.Add(dept);
            return Ok();
        }

        [HttpPut]
        public IActionResult Put([FromBody] department dept)
        {
            _service.Update(dept);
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