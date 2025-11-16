using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FullStack.Api.Data;
using FullStack.Api.Models;

namespace FullStack.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeesController : ControllerBase
    {
        private readonly AppDbContext _db;
        public EmployeesController(AppDbContext db) => _db = db;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Employee>>> GetAll()
        {
            return Ok(await _db.Employees.ToListAsync());
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<Employee>> Get(Guid id)
        {
            var emp = await _db.Employees.FindAsync(id);
            if (emp == null) return NotFound(); 
            return Ok(emp);
        }

        [HttpPost]
        public async Task<ActionResult<Employee>> Create([FromBody] Employee employee)
        {
            if (employee.Id == Guid.Empty) employee.Id = Guid.NewGuid();
            _db.Employees.Add(employee);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = employee.Id }, employee);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] Employee employee)
        {
            if (id != employee.Id) return BadRequest();
            var exists = await _db.Employees.AnyAsync(e => e.Id == id);
            if (!exists) return NotFound();

            _db.Entry(employee).State = EntityState.Modified;
            await _db.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var emp = await _db.Employees.FindAsync(id);
            if (emp == null) return NotFound();
            _db.Employees.Remove(emp);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}
