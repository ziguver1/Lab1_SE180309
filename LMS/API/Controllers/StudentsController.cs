using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;
using Services.Models.Requests;
using Services.Models.Responses;

namespace API.Controllers
{
    [Route("api/students")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentService _studentService;

        public StudentsController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        /// <summary>
        /// Get a paginated list of students
        /// </summary>
        /// <remarks>
        /// Supports searching (by fullName, email), sorting, paging, field selection, and expansion.
        /// </remarks>
        /// <param name="query">Query filtering, sorting, pagination, selection, and expansion parameters.</param>
        /// <response code="200">Successfully retrieved list of students.</response>
        /// <response code="500">Internal server error.</response>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<PagedResponse<object>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetStudents([FromQuery] QueryParameters query)
        {
            var result = await _studentService.GetAllAsync(query);

            return Ok(ApiResponse<PagedResponse<object>>.SuccessResponse(result));
        }

        /// <summary>
        /// Get a student by their ID
        /// </summary>
        /// <remarks>
        /// Returns the complete details of a specific student, including their list of enrollments.
        /// </remarks>
        /// <param name="id">The unique ID of the student.</param>
        /// <response code="200">Successfully retrieved the student.</response>
        /// <response code="404">Student not found.</response>
        /// <response code="500">Internal server error.</response>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiResponse<StudentResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetStudentById(int id)
        {
            var result = await _studentService.GetByIdAsync(id);

            if (result == null)
            {
                return NotFound(ApiResponse<object>.FailResponse("Student not found"));
            }

            return Ok(ApiResponse<StudentResponse>.SuccessResponse(result));
        }

        /// <summary>
        /// Create a new student
        /// </summary>
        /// <param name="request">The student creation request model.</param>
        /// <response code="201">Successfully created the student.</response>
        /// <response code="400">Invalid input parameters.</response>
        /// <response code="500">Internal server error.</response>
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<StudentResponse>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> CreateStudent([FromBody] CreateStudentRequest request)
        {
            if (request == null)
            {
                return BadRequest(ApiResponse<object>.FailResponse("Invalid request"));
            }

            var result = await _studentService.CreateAsync(request);

            return CreatedAtAction(
                nameof(GetStudentById),
                new { id = result.StudentId },
                ApiResponse<StudentResponse>.SuccessResponse(result, "Student created successfully")
            );
        }

        /// <summary>
        /// Update an existing student
        /// </summary>
        /// <param name="id">The unique ID of the student to update.</param>
        /// <param name="request">The student update request model.</param>
        /// <response code="200">Successfully updated the student.</response>
        /// <response code="400">Invalid input parameters.</response>
        /// <response code="404">Student not found.</response>
        /// <response code="500">Internal server error.</response>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(ApiResponse<StudentResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateStudent(int id, [FromBody] UpdateStudentRequest request)
        {
            var result = await _studentService.UpdateAsync(id, request);

            if (result == null)
            {
                return NotFound(ApiResponse<object>.FailResponse("Student not found"));
            }

            return Ok(ApiResponse<StudentResponse>.SuccessResponse(result, "Student updated successfully"));
        }

        /// <summary>
        /// Delete a student by their ID
        /// </summary>
        /// <param name="id">The unique ID of the student to delete.</param>
        /// <response code="200">Successfully deleted the student.</response>
        /// <response code="404">Student not found.</response>
        /// <response code="500">Internal server error.</response>
        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            var deleted = await _studentService.DeleteAsync(id);

            if (!deleted)
            {
                return NotFound(ApiResponse<object>.FailResponse("Student not found"));
            }

            return Ok(ApiResponse<object>.SuccessResponse(null, "Student deleted successfully"));
        }
    }
}
