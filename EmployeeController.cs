using Asp.Versioning;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SNAD_Developers_Employee_Management.DTOS;

namespace SNAD_Developers_Employee_Management.Controllers
{
    [Route("api/v[controller]")]
    [ApiVersion("1.0")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmpolyeeService _ser;

        public EmployeeController(IEmpolyeeService ser)
        {
            _ser = ser;
        }
        [HttpGet]
        public IActionResult Get()
        {
            var r = _ser.GetAll();
            return Ok(r);
        }

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var r = _ser.GetById(id);
            return Ok(r);
        }
        [HttpPost]
        public IActionResult Addemp(AddEmployeeDto dto)
        {
            var r = _ser.AddEmployee(dto);
            return Ok(r);
        }
        [HttpPut("{id}")]
        public IActionResult Post(int id, [FromQuery] UpdateEmployeeDto dto)
        {
            var r = _ser.UpdateEmployee(id, dto);
            return Ok(r);

        }
        [HttpDelete("{id}")]
        public IActionResult DeleteEmp(int id)
        {
            var r= _ser.DeleteEmployee(id);
            return Ok(r);
        }
        

    }
}
