using Asp.Versioning;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SNAD_Developers_Employee_Management.DTOS;

namespace SNAD_Developers_Employee_Management.Controllers
{
    [Route("api/v[controller]")]
    [ApiVersion("2.0")]
    [ApiController]
    public class EmployeeController2 : ControllerBase
    {
        private readonly IEmpolyeeService _ser;
        private readonly ILogger<EmployeeController2> _log;

        public EmployeeController2(IEmpolyeeService ser,ILogger<EmployeeController2> logger)
        {
            _ser = ser;
            _log = logger;
        }
        [HttpGet]
        public IActionResult Get()
        {
            _log.LogInformation("get all employee details");
            var r = _ser.GetAll();
            return Ok(r);
        }

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            _log.LogInformation("get  employee details by using id");
            var r = _ser.GetById(id);
            return Ok(r);
        }
        [HttpPost]
        public IActionResult Addemp(AddEmployeeDto dto)
        {
            _log.LogInformation(" Add all employee details");
            var r = _ser.AddEmployee(dto);
            return Ok(r);
        }
        [HttpPut("{id}")]
        public IActionResult Post(int id, [FromQuery] UpdateEmployeeDto dto)
        {
            _log.LogInformation("update employee details by using id");
            var r = _ser.UpdateEmployee(id, dto);
            return Ok(r);

        }
        [HttpDelete("{id}")]
        public IActionResult DeleteEmp(int id)
        {
            _log.LogInformation("delete employee details by using id");
            var r = _ser.DeleteEmployee(id);
            return Ok(r);
        }
        [HttpGet("pagination")]
        public IActionResult GetPages(int pageno, int pageSize)
        {
            _log.LogInformation("see the employee details using pagination");
            var r = _ser.getPages(pageno, pageSize);
            return Ok(r);
        }
        [HttpGet("search")]
        public IActionResult SearchById(int id)
        {
            _log.LogInformation("search by id");
            var r = _ser.Search(id);
            return Ok(r);
        }
        [HttpGet("sorting")]
        public IActionResult Sorting(int price)
        {
            _log.LogInformation("search by id");
            var r = _ser.sorting(price);
            return Ok(r);
        }

    }
}
