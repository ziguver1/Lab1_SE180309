using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Services.Models.Requests;
using Services.Models.Responses;
using Repositories.Entities;
using Repositories.Interfaces;
using Repositories.Implements;
using Microsoft.EntityFrameworkCore;
using Services.Interfaces;
namespace Services.Implements
{
    public class EnrollmentService : IEnrollmentService
    {
        private readonly IEnrollmentRepository _enrollmentRepository;
        private readonly ICourseRepository _courseRepository;

        public EnrollmentService(IEnrollmentRepository enrollmentRepository, ICourseRepository courseRepository)
        {
            _enrollmentRepository = enrollmentRepository;
            _courseRepository = courseRepository;
        }

        public async Task<PagedResponse<object>> GetAllAsync(QueryParameters query)
        {
            var enrollments = _enrollmentRepository.GetAll();

            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                var keyword = query.Search.ToLower();

                enrollments = enrollments.Where(x =>
                    x.Status.ToLower().Contains(keyword) ||
                    x.Student.FullName.ToLower().Contains(keyword) ||
                    x.Course.CourseName.ToLower().Contains(keyword));
            }

            enrollments = ApplySorting(enrollments, query.Sort);

            var totalItems = await enrollments.CountAsync();

            var page = query.Page <= 0 ? 1 : query.Page;
            var size = query.Size <= 0 ? 10 : query.Size;

            var entities = await enrollments
                .Skip((page - 1) * size)
                .Take(size)
                .ToListAsync();

            var responses = entities
                .Select(x => MapToResponse(x, query.Expand))
                .ToList();

            var selectedItems = responses
                .Select(x => SelectFields(x, query.Fields))
                .ToList();

            return new PagedResponse<object>
            {
                Items = selectedItems,
                Pagination = new PaginationMetadata
                {
                    Page = page,
                    PageSize = size,
                    TotalItems = totalItems,
                    TotalPages = (int)Math.Ceiling(totalItems / (double)size)
                }
            };
        }

        public async Task<EnrollmentResponse?> GetByIdAsync(int id)
        {
            var enrollment = await _enrollmentRepository.GetByIdWithDetailsAsync(id);

            if (enrollment == null)
            {
                return null;
            }

            return MapToResponse(enrollment, "student,course");
        }

        public async Task<EnrollmentResponse> CreateAsync(CreateEnrollmentRequest request)
        {
            var enrollment = new Enrollment
            {
                StudentId = request.StudentId,
                CourseId = request.CourseId,
                EnrollDate = request.EnrollDate,
                Status = request.Status
            };

            var created = await _enrollmentRepository.CreateAsync(enrollment);

            var result = await _enrollmentRepository.GetByIdWithDetailsAsync(created.EnrollmentId);

            return MapToResponse(result!, "student,course");
        }

        public async Task<EnrollmentResponse?> UpdateAsync(int id, UpdateEnrollmentRequest request)
        {
            var enrollment = await _enrollmentRepository.GetByIdAsync(id);

            if (enrollment == null)
            {
                return null;
            }

            enrollment.StudentId = request.StudentId;
            enrollment.CourseId = request.CourseId;
            enrollment.EnrollDate = request.EnrollDate;
            enrollment.Status = request.Status;

            await _enrollmentRepository.UpdateAsync(enrollment);

            var result = await _enrollmentRepository.GetByIdWithDetailsAsync(id);

            return MapToResponse(result!, "student,course");
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var enrollment = await _enrollmentRepository.GetByIdAsync(id);

            if (enrollment == null)
            {
                return false;
            }

            await _enrollmentRepository.DeleteAsync(enrollment);
            return true;
        }

        private IQueryable<Enrollment> ApplySorting(IQueryable<Enrollment> enrollments, string? sort)
        {
            if (string.IsNullOrWhiteSpace(sort))
            {
                return enrollments.OrderBy(x => x.EnrollmentId);
            }

            var fields = sort.Split(',', StringSplitOptions.RemoveEmptyEntries);
            IOrderedQueryable<Enrollment>? ordered = null;

            foreach (var field in fields)
            {
                var trimmed = field.Trim();
                var desc = trimmed.StartsWith("-");
                var prop = desc ? trimmed[1..].ToLower() : trimmed.ToLower();

                if (ordered == null)
                {
                    ordered = prop switch
                    {
                        "enrolldate" => desc ? enrollments.OrderByDescending(x => x.EnrollDate) : enrollments.OrderBy(x => x.EnrollDate),
                        "status" => desc ? enrollments.OrderByDescending(x => x.Status) : enrollments.OrderBy(x => x.Status),
                        "studentid" => desc ? enrollments.OrderByDescending(x => x.StudentId) : enrollments.OrderBy(x => x.StudentId),
                        "courseid" => desc ? enrollments.OrderByDescending(x => x.CourseId) : enrollments.OrderBy(x => x.CourseId),
                        _ => enrollments.OrderBy(x => x.EnrollmentId)
                    };
                }
                else
                {
                    ordered = prop switch
                    {
                        "enrolldate" => desc ? ordered.ThenByDescending(x => x.EnrollDate) : ordered.ThenBy(x => x.EnrollDate),
                        "status" => desc ? ordered.ThenByDescending(x => x.Status) : ordered.ThenBy(x => x.Status),
                        "studentid" => desc ? ordered.ThenByDescending(x => x.StudentId) : ordered.ThenBy(x => x.StudentId),
                        "courseid" => desc ? ordered.ThenByDescending(x => x.CourseId) : ordered.ThenBy(x => x.CourseId),
                        _ => ordered
                    };
                }
            }

            return ordered ?? enrollments.OrderBy(x => x.EnrollmentId);
        }

        private EnrollmentResponse MapToResponse(Enrollment enrollment, string? expand)
        {
            var expands = string.IsNullOrWhiteSpace(expand)
                ? new List<string>()
                : expand.Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(x => x.Trim().ToLower())
                    .ToList();

            var includeStudent = expands.Contains("student");
            var includeCourse = expands.Contains("course");

            return new EnrollmentResponse
            {
                EnrollmentId = enrollment.EnrollmentId,
                StudentId = enrollment.StudentId,
                CourseId = enrollment.CourseId,
                EnrollDate = enrollment.EnrollDate,
                Status = enrollment.Status,

                Student = includeStudent && enrollment.Student != null
                    ? new StudentShortResponse
                    {
                        StudentId = enrollment.Student.StudentId,
                        FullName = enrollment.Student.FullName,
                        Email = enrollment.Student.Email
                    }
                    : null,

                Course = includeCourse && enrollment.Course != null
                    ? new CourseResponse
                    {
                        CourseId = enrollment.Course.CourseId,
                        CourseName = enrollment.Course.CourseName,
                        SemesterId = enrollment.Course.SemesterId,
                        SemesterName = enrollment.Course.Semester?.SemesterName,
                        SubjectId = enrollment.Course.SubjectId,
                        SubjectCode = enrollment.Course.Subject?.SubjectCode,
                        SubjectName = enrollment.Course.Subject?.SubjectName
                    }
                    : null
            };
        }

        private object SelectFields(EnrollmentResponse enrollment, string? fields)
        {
            if (string.IsNullOrWhiteSpace(fields))
            {
                return enrollment;
            }

            var selected = fields.Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim().ToLower())
                .ToList();

            var result = new Dictionary<string, object?>();

            if (selected.Contains("enrollmentid")) result["enrollmentId"] = enrollment.EnrollmentId;
            if (selected.Contains("studentid")) result["studentId"] = enrollment.StudentId;
            if (selected.Contains("courseid")) result["courseId"] = enrollment.CourseId;
            if (selected.Contains("enrolldate")) result["enrollDate"] = enrollment.EnrollDate;
            if (selected.Contains("status")) result["status"] = enrollment.Status;

            return result;
        }

        public async Task<PagedResponse<object>?> GetEnrollmentsByCourseIdAsync(int courseId, QueryParameters query)
        {
            var course = await _courseRepository.GetByIdAsync(courseId);
            if (course == null)
            {
                return null;
            }

            var enrollments = _enrollmentRepository.GetAll().Where(x => x.CourseId == courseId);

            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                var keyword = query.Search.ToLower();

                enrollments = enrollments.Where(x =>
                    x.Status.ToLower().Contains(keyword) ||
                    x.Student.FullName.ToLower().Contains(keyword) ||
                    x.Course.CourseName.ToLower().Contains(keyword));
            }

            enrollments = ApplySorting(enrollments, query.Sort);

            var totalItems = await enrollments.CountAsync();

            var page = query.Page <= 0 ? 1 : query.Page;
            var size = query.Size <= 0 ? 10 : query.Size;

            var entities = await enrollments
                .Skip((page - 1) * size)
                .Take(size)
                .ToListAsync();

            var responses = entities
                .Select(x => MapToResponse(x, query.Expand))
                .ToList();

            var selectedItems = responses
                .Select(x => SelectFields(x, query.Fields))
                .ToList();

            return new PagedResponse<object>
            {
                Items = selectedItems,
                Pagination = new PaginationMetadata
                {
                    Page = page,
                    PageSize = size,
                    TotalItems = totalItems,
                    TotalPages = (int)Math.Ceiling(totalItems / (double)size)
                }
            };
        }
    }
}
