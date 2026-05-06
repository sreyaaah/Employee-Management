using Employee.api.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Employee.api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeMasterController : ControllerBase
    {
        public readonly EmployeeDbContext _context;
        public EmployeeMasterController(EmployeeDbContext context)
        {
            _context = context;
        }
         [HttpGet]
         public async Task<IActionResult> GetAll()
         {
             try
             {
                var data = await (from emp in _context.Employees

                                  join des in _context.Designations
                                      on emp.designationId equals des.designationId
                                      into desGroup
                                  from des in desGroup.DefaultIfEmpty()

                                  join dept in _context.Departments
                                      on des.departmentId equals dept.departmentId
                                      into deptGroup
                                  from dept in deptGroup.DefaultIfEmpty()

                                  select new
                                  {
                                      emp.employeeId,
                                      emp.name,
                                      emp.contactNo,
                                      emp.email,
                                      emp.city,
                                      emp.state,
                                      emp.pincode,
                                      emp.AltContactNo,
                                      emp.address,
                                      emp.designationId,
                                      designationName = des != null ? des.designationName : "",
                                      departmentId = dept != null ? dept.departmentId : 0,
                                      departmentName = dept != null ? dept.departmentName : "",
                                      emp.role,
                                      emp.createdDate,
                                      emp.modifiedDate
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
                var employee = await _context.Employees.FindAsync(id);
                if (employee == null)
                    return NotFound(new { message = "Employee not found" });
                return Ok(employee);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
         }
         [HttpPost]
         public async Task<IActionResult> Create([FromBody] EmployeeModel model)
         {
             try
             {
                 if (!ModelState.IsValid)
                     return BadRequest(ModelState);
                bool exists = await _context.Employees.AnyAsync(x => x.contactNo == model.contactNo || x.email == model.email);
                 if (exists)
                     return BadRequest(new { message = "Contact No or Email alreasy exist" });

                 model.createdDate = DateTime.Now;
                 model.modifiedDate = DateTime.Now;

                 _context.Employees.Add(model);
                 await _context.SaveChangesAsync();
                 return Ok(new { message = "Employee created successfully" });
             }
             catch (Exception ex)
             {
                 return StatusCode(500, new { message = ex.Message });
             }
        }
            [HttpPut("{id}")]
            public async Task<IActionResult> Update(int id, [FromBody] EmployeeModel model)
            {
                try
                {
                    if (id!=model.employeeId)
                        return BadRequest("ID Mismatch");
                    if (!ModelState.IsValid)
                        return BadRequest(ModelState);
    
                    var existing = await _context.Employees.FindAsync(id);
                    if (existing == null)
                        return NotFound(new { message = "Employee not found" });
    
                   bool exists = await _context.Employees
                    .AnyAsync(x => (x.contactNo == model.contactNo || x.email == model.email) && x.employeeId != id);
                    if (exists)
                        return BadRequest(new { message = "Contact No or Email alreasy exist" });

                    existing.name = model.name;
                    existing.contactNo = model.contactNo;
                    existing.AltContactNo = model.AltContactNo;
                    existing.email = model.email;
                    existing.city = model.city;
                    existing.state = model.state;
                    existing.pincode = model.pincode;
                    existing.address = model.address;
                    existing.designationId = model.designationId;
                    existing.modifiedDate = DateTime.Now;

                    await _context.SaveChangesAsync();
                    return Ok(new { message = "Employee updated successfully" });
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
                    var employee = await _context.Employees.FindAsync(id);
                    if (employee == null)
                        return NotFound(new { message = "Employee not found" });
    
                    _context.Employees.Remove(employee);
                    await _context.SaveChangesAsync();
                    return Ok(new { message = "Employee deleted successfully" });
                }
                catch (Exception ex)
                {
                    return StatusCode(500, new { message = ex.Message });
                }
            }
        [HttpGet("filter")]
        public async Task<IActionResult> Filter( 
            string? search, 
            int? designationId, 
            string? sortBy="name", 
            string? sortDir="asc", 
            int pageNumber=1, 
            int pageSize=10)
        {
            try
            {
                var query = _context.Employees.AsQueryable();
                   if (!string.IsNullOrEmpty(search)) 
                   { 
                        query = query.Where(x => 
                            x.name.Contains(search) || 
                            x.contactNo.Contains(search) || 
                            x.email.Contains(search) ||
                            x.city.Contains(search));
                   }
                   if (designationId.HasValue)
                   {
                            query = query.Where(x => x.designationId == designationId);
                   }
                   switch(sortBy?.ToLower())
                   {
                        case "name":
                            query = sortDir.ToLower() == "desc" 
                                ? query.OrderByDescending(x => x.name) 
                                : query.OrderBy(x => x.name);
                            break;
                        case "createddate":
                            query = sortDir.ToLower() == "desc" 
                                ? query.OrderByDescending(x => x.createdDate) 
                                : query.OrderBy(x => x.createdDate);
                            break;
                        default:
                            query = query.OrderBy(x => x.employeeId);
                            break;
                   }
                   int totalRecords = await query.CountAsync();
                   var data= await query
                        .Skip((pageNumber - 1) * pageSize)
                        .Take(pageSize)
                        .ToListAsync();
                return Ok(new
                {
                    TotalRecords=totalRecords,
                    PageNumber=pageNumber,
                    PageSize=pageSize,
                    Data=data
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto model)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);
                var user = await _context.Employees
                    .FirstOrDefaultAsync(x => x.email == model.email && x.contactNo == model.contactNo);
                if (user == null)
                    return Unauthorized(new { message = "Invalid Email or Password" });
                        
                return Ok(new { 
                    message = "Login successful",
                    Data = new
                    {
                        user.employeeId,
                        user.name,
                        user.email,
                        user.contactNo,
                        user.designationId,
                        user.role                    }
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }
    }
}
