namespace NADRASystem.Controllers
{
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using NADRASystem.Services;

    [ApiController]
    [Route("api/[controller]")]
    public class CitizenController : ControllerBase
    {
        private readonly CitizenService _service;

        public CitizenController(CitizenService service)
        {
            _service = service;
        }

        [HttpGet("verify/{cnic}")]
        [Authorize(Roles = "Admin,DepartmentOfficer")]
        public IActionResult VerifyCitizen(string cnic)
        {
            var citizen = _service.VerifyCitizen(cnic);
            if (citizen == null)
            {
                return NotFound("Citizen not found");
            }
            return Ok(citizen);
        }

        [HttpPost("register")]
        [Authorize(Roles = "DepartmentOfficer")]
        public IActionResult RegisterCitizen([FromBody] CreateCitizenDto dto)
        {
            try
            {
                var citizen = _service.RegisterCitizen(dto);
                return Ok(citizen);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult GetAllCitizens()
        {
            var citizens = _service.GetAllCitizens();
            return Ok(citizens);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult UpdateCitizen(int id, [FromBody] CitizenModel citizen)
        {
            try
            {
                var updated = _service.UpdateCitizen(id, citizen);
                return Ok(updated);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }

}
