using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;
using Services.Models.Requests;
using Services.Models.Responses;
namespace API.Controllers
{
    [Route("api/subjects")]
    [ApiController]
    public class SubjectsController : ControllerBase
    {
        private readonly ISubjectService _subjectService;

        public SubjectsController(ISubjectService subjectService)
        {
            _subjectService = subjectService;
        }

        /// <summary>
        /// Get a paginated list of subjects
        /// </summary>
        /// <remarks>
        /// Supports searching (by subjectCode, subjectName), sorting, paging, field selection, and expansion.
        /// </remarks>
        /// <param name="query">Query filtering, sorting, pagination, selection, and expansion parameters.</param>
        /// <response code="200">Successfully retrieved list of subjects.</response>
        /// <response code="500">Internal server error.</response>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<PagedResponse<object>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetSubjects([FromQuery] QueryParameters query)
        {
            var result = await _subjectService.GetAllAsync(query);
            return Ok(ApiResponse<PagedResponse<object>>.SuccessResponse(result));
        }

        /// <summary>
        /// Get a subject by its ID
        /// </summary>
        /// <remarks>
        /// Returns the complete details of a specific subject, including its list of courses.
        /// </remarks>
        /// <param name="id">The unique ID of the subject.</param>
        /// <response code="200">Successfully retrieved the subject.</response>
        /// <response code="404">Subject not found.</response>
        /// <response code="500">Internal server error.</response>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiResponse<SubjectResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetSubjectById(int id)
        {
            var result = await _subjectService.GetByIdAsync(id);

            if (result == null)
            {
                return NotFound(ApiResponse<object>.FailResponse("Subject not found"));
            }

            return Ok(ApiResponse<SubjectResponse>.SuccessResponse(result));
        }

        /// <summary>
        /// Create a new subject
        /// </summary>
        /// <param name="request">The subject creation request model.</param>
        /// <response code="201">Successfully created the subject.</response>
        /// <response code="400">Invalid input parameters.</response>
        /// <response code="500">Internal server error.</response>
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<SubjectResponse>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> CreateSubject([FromBody] CreateSubjectRequest request)
        {
            var result = await _subjectService.CreateAsync(request);

            return CreatedAtAction(
                nameof(GetSubjectById),
                new { id = result.SubjectId },
                ApiResponse<SubjectResponse>.SuccessResponse(result, "Subject created successfully")
            );
        }

        /// <summary>
        /// Update an existing subject
        /// </summary>
        /// <param name="id">The unique ID of the subject to update.</param>
        /// <param name="request">The subject update request model.</param>
        /// <response code="200">Successfully updated the subject.</response>
        /// <response code="400">Invalid input parameters.</response>
        /// <response code="404">Subject not found.</response>
        /// <response code="500">Internal server error.</response>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(ApiResponse<SubjectResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateSubject(int id, [FromBody] UpdateSubjectRequest request)
        {
            var result = await _subjectService.UpdateAsync(id, request);

            if (result == null)
            {
                return NotFound(ApiResponse<object>.FailResponse("Subject not found"));
            }

            return Ok(ApiResponse<SubjectResponse>.SuccessResponse(result, "Subject updated successfully"));
        }

        /// <summary>
        /// Delete a subject by its ID
        /// </summary>
        /// <param name="id">The unique ID of the subject to delete.</param>
        /// <response code="200">Successfully deleted the subject.</response>
        /// <response code="404">Subject not found.</response>
        /// <response code="500">Internal server error.</response>
        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteSubject(int id)
        {
            var deleted = await _subjectService.DeleteAsync(id);

            if (!deleted)
            {
                return NotFound(ApiResponse<object>.FailResponse("Subject not found"));
            }

            return Ok(ApiResponse<object>.SuccessResponse(null, "Subject deleted successfully"));
        }
    }
}
