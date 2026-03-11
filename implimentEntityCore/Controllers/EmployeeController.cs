using implimentEntityCore.Infrastructure.Command;
using implimentEntityCore.Infrastructure.Query;
using implimentEntityCore.Model.Entity;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace implimentEntityCore.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IMediator _med;
        public EmployeeController(IMediator med)
        {
            _med = med;
        }
        [HttpGet]
        public async Task<IActionResult> GetEmployee()
        {
            var resp = await _med.Send(new GetEmployeeListQuery());
            return Ok(resp);
        }
        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetEmployeeById(string id)
        {
            var resp = await _med.Send(new GetEmployeeListByIdQuery(id));
            return Ok(resp);
        }
        [HttpPost]
        public async  Task<IActionResult> PostEmployee([FromForm] EmployeeRequest emp)
        {
            var resp= await _med.Send(new AddEmployeeCommand(emp));    
            return Ok(resp);
        }
    }
}
