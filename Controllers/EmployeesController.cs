using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Testinghost.Database;
using Testinghost.Models;

namespace Testinghost.Controllers
{
    
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public EmployeesController(AppDbContext context)
        {
            _context = context;
        }

        // ✅ Get All
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_context.Employees.ToList());
        }

        // ✅ Get by Id
        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var emp = _context.Employees.Find(id);
            if (emp == null) return NotFound();
            return Ok(emp);
        }

        // ✅ Create
        [HttpPost]
        public IActionResult Create(Employee emp)
        {
            _context.Employees.Add(emp);
            _context.SaveChanges();
            return CreatedAtAction(nameof(Get), new { id = emp.Id }, emp);
        }

        // ✅ Update
        [HttpPut("{id}")]
        public IActionResult Update(int id, Employee emp)
        {
            var existing = _context.Employees.Find(id);
            if (existing == null) return NotFound();

            existing.Name = emp.Name;
            existing.Department = emp.Department;
            existing.Salary = emp.Salary;

            _context.SaveChanges();
            return Ok(existing);
        }

        // ✅ Delete
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var emp = _context.Employees.Find(id);
            if (emp == null) return NotFound();

            _context.Employees.Remove(emp);
            _context.SaveChanges();
            return NoContent();
        }
    }

}
