using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;
using Services.Models.Requests;
using Services.Models.Responses;

namespace API.Controllers
{
    [Route("api/enrollments")]
    [ApiController]
    public class EnrollmentsController : ControllerBase
    {
        private readonly IEnrollmentService _enrollmentService;

        public EnrollmentsController(IEnrollmentService enrollmentService)
        {
            _enrollmentService = enrollmentService;
        }

        /// <summary>
        /// Get a paginated list of enrollments
        /// </summary>
        /// <remarks>
        /// Supports searching (by status, student name, course name), sorting, paging, field selection, and expansion (e.g. expand=student,course).
        /// </remarks>
        /// <param name="query">Query filtering, sorting, pagination, selection, and expansion parameters.</param>
        /// <response code="200">Successfully retrieved list of enrollments.</response>
        /// <response code="500">Internal server error.</response>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<PagedResponse<object>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetEnrollments([FromQuery] QueryParameters query)
        {
            var result = await _enrollmentService.GetAllAsync(query);
            return Ok(ApiResponse<PagedResponse<object>>.SuccessResponse(result));
        }

        /// <summary>
        /// Get an enrollment by its ID
        /// </summary>
        /// <remarks>
        /// Returns the complete details of a specific enrollment, including the related student and course details.
        /// </remarks>
        /// <param name="id">The unique ID of the enrollment.</param>
        /// <response code="200">Successfully retrieved the enrollment.</response>
        /// <response code="404">Enrollment not found.</response>
        /// <response code="500">Internal server error.</response>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiResponse<EnrollmentResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetEnrollmentById(int id)
        {
            var result = await _enrollmentService.GetByIdAsync(id);

            if (result == null)
            {
                return NotFound(ApiResponse<object>.FailResponse("Enrollment not found"));
            }

            return Ok(ApiResponse<EnrollmentResponse>.SuccessResponse(result));
        }

        /// <summary>
        /// Create a new enrollment
        /// </summary>
        /// <param name="request">The enrollment creation request model.</param>
        /// <response code="201">Successfully created the enrollment.</response>
        /// <response code="400">Invalid input parameters.</response>
        /// <response code="500">Internal server error.</response>
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<EnrollmentResponse>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> CreateEnrollment([FromBody] CreateEnrollmentRequest request)
        {
            var result = await _enrollmentService.CreateAsync(request);

            return CreatedAtAction(
                nameof(GetEnrollmentById),
                new { id = result.EnrollmentId },
                ApiResponse<EnrollmentResponse>.SuccessResponse(result, "Enrollment created successfully")
            );
        }

        /// <summary>
        /// Update an existing enrollment
        /// </summary>
        /// <param name="id">The unique ID of the enrollment to update.</param>
        /// <param name="request">The enrollment update request model.</param>
        /// <response code="200">Successfully updated the enrollment.</response>
        /// <response code="400">Invalid input parameters.</response>
        /// <response code="404">Enrollment not found.</response>
        /// <response code="500">Internal server error.</response>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(ApiResponse<EnrollmentResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateEnrollment(int id, [FromBody] UpdateEnrollmentRequest request)
        {
            var result = await _enrollmentService.UpdateAsync(id, request);

            if (result == null)
            {
                return NotFound(ApiResponse<object>.FailResponse("Enrollment not found"));
            }

            return Ok(ApiResponse<EnrollmentResponse>.SuccessResponse(result, "Enrollment updated successfully"));
        }

        /// <summary>
        /// Delete an enrollment by its ID
        /// </summary>
        /// <param name="id">The unique ID of the enrollment to delete.</param>
        /// <response code="200">Successfully deleted the enrollment.</response>
        /// <response code="404">Enrollment not found.</response>
        /// <response code="500">Internal server error.</response>
        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteEnrollment(int id)
        {
            var deleted = await _enrollmentService.DeleteAsync(id);

            if (!deleted)
            {
                return NotFound(ApiResponse<object>.FailResponse("Enrollment not found"));
            }

            return Ok(ApiResponse<object>.SuccessResponse(null, "Enrollment deleted successfully"));
        }
    }
}
