using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Repositories.Entities;
using Repositories.Interfaces;
using Repositories.Implements;
using Services.Models.Requests;
using Services.Models.Responses;
using Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Services.Implements
{
    public class CourseService : ICourseService
    {
        private readonly ICourseRepository _courseRepository;

        public CourseService(ICourseRepository courseRepository)
        {
            _courseRepository = courseRepository;
        }

        public async Task<PagedResponse<object>> GetAllAsync(QueryParameters query)
        {
            var courses = _courseRepository.GetAll();

            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                var keyword = query.Search.ToLower();

                courses = courses.Where(x =>
                    x.CourseName.ToLower().Contains(keyword) ||
                    x.Subject.SubjectCode.ToLower().Contains(keyword) ||
                    x.Subject.SubjectName.ToLower().Contains(keyword) ||
                    x.Semester.SemesterName.ToLower().Contains(keyword));
            }

            courses = ApplySorting(courses, query.Sort);

            var totalItems = await courses.CountAsync();

            var page = query.Page <= 0 ? 1 : query.Page;
            var size = query.Size <= 0 ? 10 : query.Size;

            var entities = await courses
                .Skip((page - 1) * size)
                .Take(size)
                .ToListAsync();

            var responses = entities
                .Select(x => MapToResponse(x))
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

        public async Task<CourseResponse?> GetByIdAsync(int id)
        {
            var course = await _courseRepository.GetByIdWithDetailsAsync(id);

            if (course == null)
            {
                return null;
            }

            return MapToResponse(course, includeEnrollments: true);
        }

        public async Task<CourseResponse> CreateAsync(CreateCourseRequest request)
        {
            var course = new Course
            {
                CourseName = request.CourseName,
                SemesterId = request.SemesterId,
                SubjectId = request.SubjectId
            };

            var created = await _courseRepository.CreateAsync(course);

            var result = await _courseRepository.GetByIdWithDetailsAsync(created.CourseId);

            return MapToResponse(result!);
        }

        public async Task<CourseResponse?> UpdateAsync(int id, UpdateCourseRequest request)
        {
            var course = await _courseRepository.GetByIdAsync(id);

            if (course == null)
            {
                return null;
            }

            course.CourseName = request.CourseName;
            course.SemesterId = request.SemesterId;
            course.SubjectId = request.SubjectId;

            await _courseRepository.UpdateAsync(course);

            var result = await _courseRepository.GetByIdWithDetailsAsync(id);

            return MapToResponse(result!);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var course = await _courseRepository.GetByIdAsync(id);

            if (course == null)
            {
                return false;
            }

            await _courseRepository.DeleteAsync(course);
            return true;
        }

        private IQueryable<Course> ApplySorting(IQueryable<Course> courses, string? sort)
        {
            if (string.IsNullOrWhiteSpace(sort))
            {
                return courses.OrderBy(x => x.CourseId);
            }

            var fields = sort.Split(',', StringSplitOptions.RemoveEmptyEntries);
            IOrderedQueryable<Course>? ordered = null;

            foreach (var field in fields)
            {
                var trimmed = field.Trim();
                var desc = trimmed.StartsWith("-");
                var prop = desc ? trimmed[1..].ToLower() : trimmed.ToLower();

                if (ordered == null)
                {
                    ordered = prop switch
                    {
                        "coursename" => desc ? courses.OrderByDescending(x => x.CourseName) : courses.OrderBy(x => x.CourseName),
                        "semesterid" => desc ? courses.OrderByDescending(x => x.SemesterId) : courses.OrderBy(x => x.SemesterId),
                        "subjectid" => desc ? courses.OrderByDescending(x => x.SubjectId) : courses.OrderBy(x => x.SubjectId),
                        _ => courses.OrderBy(x => x.CourseId)
                    };
                }
                else
                {
                    ordered = prop switch
                    {
                        "coursename" => desc ? ordered.ThenByDescending(x => x.CourseName) : ordered.ThenBy(x => x.CourseName),
                        "semesterid" => desc ? ordered.ThenByDescending(x => x.SemesterId) : ordered.ThenBy(x => x.SemesterId),
                        "subjectid" => desc ? ordered.ThenByDescending(x => x.SubjectId) : ordered.ThenBy(x => x.SubjectId),
                        _ => ordered
                    };
                }
            }

            return ordered ?? courses.OrderBy(x => x.CourseId);
        }

        private CourseResponse MapToResponse(Course course, bool includeEnrollments = false)
        {
            return new CourseResponse
            {
                CourseId = course.CourseId,
                CourseName = course.CourseName,
                SemesterId = course.SemesterId,
                SemesterName = course.Semester?.SemesterName,
                SubjectId = course.SubjectId,
                SubjectCode = course.Subject?.SubjectCode,
                SubjectName = course.Subject?.SubjectName,
                Enrollments = includeEnrollments
                    ? course.Enrollments.Select(e => new EnrollmentShortResponse
                    {
                        EnrollmentId = e.EnrollmentId,
                        Status = e.Status,
                        EnrollDate = e.EnrollDate,
                        CourseId = e.CourseId,
                        CourseName = course.CourseName,
                        SubjectCode = course.Subject?.SubjectCode ?? string.Empty
                    }).ToList()
                    : null
            };
        }

        private object SelectFields(CourseResponse course, string? fields)
        {
            if (string.IsNullOrWhiteSpace(fields))
            {
                return course;
            }

            var selected = fields.Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim().ToLower())
                .ToList();

            var result = new Dictionary<string, object?>();

            if (selected.Contains("courseid")) result["courseId"] = course.CourseId;
            if (selected.Contains("coursename")) result["courseName"] = course.CourseName;
            if (selected.Contains("semesterid")) result["semesterId"] = course.SemesterId;
            if (selected.Contains("semestername")) result["semesterName"] = course.SemesterName;
            if (selected.Contains("subjectid")) result["subjectId"] = course.SubjectId;
            if (selected.Contains("subjectcode")) result["subjectCode"] = course.SubjectCode;
            if (selected.Contains("subjectname")) result["subjectName"] = course.SubjectName;

            return result;
        }
    }
}
