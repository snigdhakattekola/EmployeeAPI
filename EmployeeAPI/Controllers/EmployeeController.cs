using EmployeeAPI.Models;
using EmployeeAPI.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace EmployeeAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {

        private readonly EmployeeService _service;

        public EmployeeController(EmployeeService service)
        {
            _service = service;
        }
        [Authorize]
        [HttpGet]
        public ActionResult<List<Employee>> GetAll()
        {
            return _service.Get();
        }
        [Authorize]
        [HttpGet("{empId}")]
        public ActionResult<Employee> Get(string empId)
        {
            var emp = _service.Get(empId);
            if (emp == null) return NotFound();
            return emp;
        }
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public ActionResult<Employee> Create(Employee emp)
        {
            _service.Create(emp);
            return emp;
        }
        [Authorize(Roles = "Admin")]
        [HttpPut("{empId}")]
        public IActionResult Update(string empId, Employee emp)
        {
            var existing = _service.Get(empId);
            if (existing == null) return NotFound();

            _service.Update(empId, emp);
            return NoContent();
        }
        [Authorize(Roles = "Admin")]
        [HttpDelete("{empId}")]
        public IActionResult Delete(string empId)
        {
            var emp = _service.Get(empId);
            if (emp == null) return NotFound();

            _service.Remove(empId);
            return NoContent();
        }
    }
}

