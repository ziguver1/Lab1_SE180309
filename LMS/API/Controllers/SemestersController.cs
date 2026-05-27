using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;
using Services.Models.Requests;
using Services.Models.Responses;

namespace API.Controllers
{
    [Route("api/semesters")]
    [ApiController]
    public class SemestersController : ControllerBase
    {
        private readonly ISemesterService _semesterService;

        public SemestersController(ISemesterService semesterService)
        {
            _semesterService = semesterService;
        }

        /// <summary>
        /// Get a paginated list of semesters
        /// </summary>
        /// <remarks>
        /// Supports searching (by semesterName), sorting, paging, field selection, and expansion.
        /// </remarks>
        /// <param name="query">Query filtering, sorting, pagination, selection, and expansion parameters.</param>
        /// <response code="200">Successfully retrieved list of semesters.</response>
        /// <response code="500">Internal server error.</response>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<PagedResponse<object>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetSemesters([FromQuery] QueryParameters query)
        {
            var result = await _semesterService.GetAllAsync(query);
            return Ok(ApiResponse<PagedResponse<object>>.SuccessResponse(result));
        }

        /// <summary>
        /// Get a semester by its ID
        /// </summary>
        /// <remarks>
        /// Returns the complete details of a specific semester, including its list of courses.
        /// </remarks>
        /// <param name="id">The unique ID of the semester.</param>
        /// <response code="200">Successfully retrieved the semester.</response>
        /// <response code="404">Semester not found.</response>
        /// <response code="500">Internal server error.</response>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiResponse<SemesterResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetSemesterById(int id)
        {
            var result = await _semesterService.GetByIdAsync(id);

            if (result == null)
            {
                return NotFound(ApiResponse<object>.FailResponse("Semester not found"));
            }

            return Ok(ApiResponse<SemesterResponse>.SuccessResponse(result));
        }

        /// <summary>
        /// Create a new semester
        /// </summary>
        /// <param name="request">The semester creation request model.</param>
        /// <response code="201">Successfully created the semester.</response>
        /// <response code="400">Invalid input parameters.</response>
        /// <response code="500">Internal server error.</response>
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<SemesterResponse>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> CreateSemester([FromBody] CreateSemesterRequest request)
        {
            var result = await _semesterService.CreateAsync(request);

            return CreatedAtAction(
                nameof(GetSemesterById),
                new { id = result.SemesterId },
                ApiResponse<SemesterResponse>.SuccessResponse(result, "Semester created successfully")
            );
        }

        /// <summary>
        /// Update an existing semester
        /// </summary>
        /// <param name="id">The unique ID of the semester to update.</param>
        /// <param name="request">The semester update request model.</param>
        /// <response code="200">Successfully updated the semester.</response>
        /// <response code="400">Invalid input parameters.</response>
        /// <response code="404">Semester not found.</response>
        /// <response code="500">Internal server error.</response>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(ApiResponse<SemesterResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateSemester(int id, [FromBody] UpdateSemesterRequest request)
        {
            var result = await _semesterService.UpdateAsync(id, request);

            if (result == null)
            {
                return NotFound(ApiResponse<object>.FailResponse("Semester not found"));
            }

            return Ok(ApiResponse<SemesterResponse>.SuccessResponse(result, "Semester updated successfully"));
        }

        /// <summary>
        /// Delete a semester by its ID
        /// </summary>
        /// <param name="id">The unique ID of the semester to delete.</param>
        /// <response code="200">Successfully deleted the semester.</response>
        /// <response code="404">Semester not found.</response>
        /// <response code="500">Internal server error.</response>
        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteSemester(int id)
        {
            var deleted = await _semesterService.DeleteAsync(id);

            if (!deleted)
            {
                return NotFound(ApiResponse<object>.FailResponse("Semester not found"));
            }

            return Ok(ApiResponse<object>.SuccessResponse(null, "Semester deleted successfully"));
        }
    }
}
