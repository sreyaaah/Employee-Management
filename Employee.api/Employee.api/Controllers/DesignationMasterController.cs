using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Employee.api.Model;

namespace Employee.api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DesignationMasterController : ControllerBase
    {
        private readonly EmployeeDbContext _context;

        public DesignationMasterController(EmployeeDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var data = await (from d in _context.Designations
                                  join dept in _context.Departments
                                  on d.departmentId equals dept.departmentId
                                  select new
                                  {
                                      d.designationId,
                                      d.designationName,
                                      d.departmentId,
                                      departmentName=dept.departmentName
                                  }).ToListAsync();
                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var designation = await _context.Designations.FindAsync(id);

                if (designation == null)
                    return NotFound(new { message = "Designation not found" });

                return Ok(designation);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Designation model)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                await _context.Designations.AddAsync(model);
                await _context.SaveChangesAsync();

                return Ok(new { message = "Designation created successfully",data = model});
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Designation model)
        {
            try
            {
                if (id != model.designationId)
                    return BadRequest(new { message = "ID mismatch" });

                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var existing = await _context.Designations.FindAsync(id);

                if (existing == null)
                    return NotFound(new { message = "Designation not found" });

                existing.designationName = model.designationName;
                existing.departmentId = model.departmentId;

                await _context.SaveChangesAsync();

                return Ok(new { message = "Designation updated successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var designation = await _context.Designations
                    .FirstOrDefaultAsync(x => x.designationId == id);

                if (designation == null)
                    return NotFound(new { message = "Designation not found" });

                _context.Designations.Remove(designation);
                await _context.SaveChangesAsync();

                return Ok(new { message = "Designation deleted successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [HttpGet("filter")]
        public async Task<IActionResult> Filter(int? departmentId, string? name)
        {
            try
            {
                var query = _context.Designations.AsQueryable();

                if (departmentId.HasValue)
                    query = query.Where(x => x.departmentId == departmentId.Value);

                if (!string.IsNullOrWhiteSpace(name))
                    query = query.Where(x => x.designationName.Contains(name));

                var result = await query.ToListAsync();

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }
    }
}