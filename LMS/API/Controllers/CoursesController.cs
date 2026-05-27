using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;
using Services.Models.Requests;
using Services.Models.Responses;

namespace API.Controllers
{
    [Route("api/courses")]
    [ApiController]
    public class CoursesController : ControllerBase
    {
        private readonly ICourseService _courseService;
        private readonly IEnrollmentService _enrollmentService;

        public CoursesController(ICourseService courseService, IEnrollmentService enrollmentService)
        {
            _courseService = courseService;
            _enrollmentService = enrollmentService;
        }

        /// <summary>
        /// Get a paginated list of courses
        /// </summary>
        /// <remarks>
        /// Supports searching (by courseName, subjectCode, subjectName, semesterName), sorting, paging, field selection, and expansion.
        /// </remarks>
        /// <param name="query">Query filtering, sorting, pagination, field selection, and expansion parameters.</param>
        /// <response code="200">Successfully retrieved list of courses.</response>
        /// <response code="500">Internal server error.</response>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<PagedResponse<object>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetCourses([FromQuery] QueryParameters query)
        {
            var result = await _courseService.GetAllAsync(query);
            return Ok(ApiResponse<PagedResponse<object>>.SuccessResponse(result));
        }

        /// <summary>
        /// Get a course by its ID
        /// </summary>
        /// <remarks>
        /// Returns the complete details of a specific course, including its list of enrollments.
        /// </remarks>
        /// <param name="id">The unique ID of the course.</param>
        /// <response code="200">Successfully retrieved the course.</response>
        /// <response code="404">Course not found.</response>
        /// <response code="500">Internal server error.</response>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiResponse<CourseResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetCourseById(int id)
        {
            var result = await _courseService.GetByIdAsync(id);

            if (result == null)
            {
                return NotFound(ApiResponse<object>.FailResponse("Course not found"));
            }

            return Ok(ApiResponse<CourseResponse>.SuccessResponse(result));
        }

        /// <summary>
        /// Create a new course
        /// </summary>
        /// <param name="request">The course creation request model.</param>
        /// <response code="201">Successfully created the course.</response>
        /// <response code="400">Invalid input parameters.</response>
        /// <response code="500">Internal server error.</response>
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<CourseResponse>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> CreateCourse([FromBody] CreateCourseRequest request)
        {
            var result = await _courseService.CreateAsync(request);

            return CreatedAtAction(
                nameof(GetCourseById),
                new { id = result.CourseId },
                ApiResponse<CourseResponse>.SuccessResponse(result, "Course created successfully")
            );
        }

        /// <summary>
        /// Update an existing course
        /// </summary>
        /// <param name="id">The unique ID of the course to update.</param>
        /// <param name="request">The course update request model.</param>
        /// <response code="200">Successfully updated the course.</response>
        /// <response code="400">Invalid input parameters.</response>
        /// <response code="404">Course not found.</response>
        /// <response code="500">Internal server error.</response>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(ApiResponse<CourseResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateCourse(int id, [FromBody] UpdateCourseRequest request)
        {
            var result = await _courseService.UpdateAsync(id, request);

            if (result == null)
            {
                return NotFound(ApiResponse<object>.FailResponse("Course not found"));
            }

            return Ok(ApiResponse<CourseResponse>.SuccessResponse(result, "Course updated successfully"));
        }

        /// <summary>
        /// Delete a course by its ID
        /// </summary>
        /// <param name="id">The unique ID of the course to delete.</param>
        /// <response code="200">Successfully deleted the course.</response>
        /// <response code="404">Course not found.</response>
        /// <response code="500">Internal server error.</response>
        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteCourse(int id)
        {
            var deleted = await _courseService.DeleteAsync(id);

            if (!deleted)
            {
                return NotFound(ApiResponse<object>.FailResponse("Course not found"));
            }

            return Ok(ApiResponse<object>.SuccessResponse(null, "Course deleted successfully"));
        }

        /// <summary>
        /// Get enrollments of a specific course
        /// </summary>
        /// <remarks>
        /// Supports searching (by student name, email, enrollment status), sorting, paging, field selection, and expansion (e.g. expand=student).
        /// </remarks>
        /// <param name="id">The unique ID of the course.</param>
        /// <param name="query">Query parameters for searching, sorting, paging, selection, and expansion.</param>
        /// <response code="200">Successfully retrieved the list of enrollments.</response>
        /// <response code="404">Course not found.</response>
        /// <response code="500">Internal server error.</response>
        [HttpGet("{id}/enrollments")]
        [ProducesResponseType(typeof(ApiResponse<PagedResponse<object>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetCourseEnrollments(int id, [FromQuery] QueryParameters query)
        {
            var result = await _enrollmentService.GetEnrollmentsByCourseIdAsync(id, query);

            if (result == null)
            {
                return NotFound(ApiResponse<object>.FailResponse("Course not found"));
            }

            return Ok(ApiResponse<PagedResponse<object>>.SuccessResponse(result));
        }
    }
}
