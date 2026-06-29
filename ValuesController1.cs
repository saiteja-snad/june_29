using Asp.Versioning;
using HospitalManagementSystem.Data;
using HospitalManagementSystem.DTOS;
using HospitalManagementSystem.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagementSystem.Controllers
{
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    [ApiVersion("2.0")]
    public class ValuesController1 : ControllerBase
    {
       
            public readonly IPatientService _ser;

            public ValuesController1(IPatientService ser)
            {
                _ser = ser;
            }
            [HttpGet]
            public IActionResult getAll()
            {
                var r = _ser.GetAllPatients();
                return Ok(r);

            }
            [HttpPost]
            public IActionResult Addall(AddPatient patient)
            {
                var r = _ser.Addall(patient);
                return Ok(r);
            }
            [HttpGet("{id}")]
            public IActionResult getbyid(int id)
            {
                var r = _ser.GetById(id);
                return Ok(r);
            }
            [HttpPut]
            public IActionResult update(int id, UpdatePatientDto patient)
            {
                var r = _ser.Update(id, patient);
                return Ok(r);
            }
            [HttpDelete]
            public IActionResult delete(int id)
            {
                return Ok(_ser.Delete(id));
            }
            [HttpGet("pagination")]
            public IActionResult getAllpages([FromQuery] PaginationDto paginationDto)
            {
                var r = _ser.getAllPage(paginationDto);
                return Ok(r);
            }
        [HttpGet("disease")]
        public IActionResult getdisease([FromQuery]string disease)
        {
            var r=_ser.getdisease(disease);
            return Ok(r);
        }

        }
    }

