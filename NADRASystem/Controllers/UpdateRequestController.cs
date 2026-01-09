using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NADRASystem.Services;

namespace NADRASystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UpdateRequestController : ControllerBase
    {
        private readonly UpdateRequestService _service;

        public UpdateRequestController(UpdateRequestService service)
        {
            _service = service;
        }

        [HttpPost]
        [Authorize(Roles = "DepartmentOfficer")]
        public IActionResult SubmitRequest([FromBody] UpdateRequestDto dto)
        {
            try
            {
                // In real app, get department ID from JWT token
                int departmentId = 1;
                var request = _service.SubmitUpdateRequest(departmentId, dto);
                return Ok(request);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult GetAllRequests()
        {
            var requests = _service.GetAllRequests();
            return Ok(requests);
        }

        [HttpPut("{id}/approve")]
        [Authorize(Roles = "Admin")]
        public IActionResult ApproveRequest(int id)
        {
            try
            {
                var request = _service.ApproveRequest(id);
                return Ok(request);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}/reject")]
        [Authorize(Roles = "Admin")]
        public IActionResult RejectRequest(int id)
        {
            try
            {
                var request = _service.RejectRequest(id);
                return Ok(request);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("department")]
        [Authorize(Roles = "DepartmentOfficer")]
        public IActionResult GetMyRequests()
        {
            // In real app, get department ID from JWT token
            int departmentId = 1;
            var requests = _service.GetDepartmentRequests(departmentId);
            return Ok(requests);
        }
    }
}
