using Repositories.Entities;
using Repositories.Interfaces;
using Services.Interfaces;
using Services.Models.Requests;
using Services.Models.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Services.Implements
{
    public class SemesterService : ISemesterService
    {
        private readonly ISemesterRepository _semesterRepository;

        public SemesterService(ISemesterRepository semesterRepository)
        {
            _semesterRepository = semesterRepository;
        }

        public async Task<PagedResponse<object>> GetAllAsync(QueryParameters query)
        {
            var semesters = _semesterRepository.GetAll();

            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                var keyword = query.Search.ToLower();

                semesters = semesters.Where(x =>
                    x.SemesterName.ToLower().Contains(keyword));
            }

            semesters = ApplySorting(semesters, query.Sort);

            var totalItems = await semesters.CountAsync();

            var page = query.Page <= 0 ? 1 : query.Page;
            var size = query.Size <= 0 ? 10 : query.Size;

            var entities = await semesters
                .Skip((page - 1) * size)
                .Take(size)
                .ToListAsync();

            var responses = entities.Select(x => MapToResponse(x)).ToList();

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

        public async Task<SemesterResponse?> GetByIdAsync(int id)
        {
            var semester = await _semesterRepository.GetByIdWithCoursesAsync(id);

            if (semester == null)
            {
                return null;
            }

            return MapToResponse(semester, includeCourses: true);
        }

        public async Task<SemesterResponse> CreateAsync(CreateSemesterRequest request)
        {
            var semester = new Semester
            {
                SemesterName = request.SemesterName,
                StartDate = request.StartDate,
                EndDate = request.EndDate
            };

            var created = await _semesterRepository.CreateAsync(semester);

            return MapToResponse(created);
        }

        public async Task<SemesterResponse?> UpdateAsync(int id, UpdateSemesterRequest request)
        {
            var semester = await _semesterRepository.GetByIdAsync(id);

            if (semester == null)
            {
                return null;
            }

            semester.SemesterName = request.SemesterName;
            semester.StartDate = request.StartDate;
            semester.EndDate = request.EndDate;

            await _semesterRepository.UpdateAsync(semester);

            return MapToResponse(semester);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var semester = await _semesterRepository.GetByIdAsync(id);

            if (semester == null)
            {
                return false;
            }

            await _semesterRepository.DeleteAsync(semester);
            return true;
        }

        private IQueryable<Semester> ApplySorting(IQueryable<Semester> semesters, string? sort)
        {
            if (string.IsNullOrWhiteSpace(sort))
            {
                return semesters.OrderBy(x => x.SemesterId);
            }

            var fields = sort.Split(',', StringSplitOptions.RemoveEmptyEntries);
            IOrderedQueryable<Semester>? ordered = null;

            foreach (var field in fields)
            {
                var trimmed = field.Trim();
                var desc = trimmed.StartsWith("-");
                var prop = desc ? trimmed[1..].ToLower() : trimmed.ToLower();

                if (ordered == null)
                {
                    ordered = prop switch
                    {
                        "semestername" => desc ? semesters.OrderByDescending(x => x.SemesterName) : semesters.OrderBy(x => x.SemesterName),
                        "startdate" => desc ? semesters.OrderByDescending(x => x.StartDate) : semesters.OrderBy(x => x.StartDate),
                        "enddate" => desc ? semesters.OrderByDescending(x => x.EndDate) : semesters.OrderBy(x => x.EndDate),
                        _ => semesters.OrderBy(x => x.SemesterId)
                    };
                }
                else
                {
                    ordered = prop switch
                    {
                        "semestername" => desc ? ordered.ThenByDescending(x => x.SemesterName) : ordered.ThenBy(x => x.SemesterName),
                        "startdate" => desc ? ordered.ThenByDescending(x => x.StartDate) : ordered.ThenBy(x => x.StartDate),
                        "enddate" => desc ? ordered.ThenByDescending(x => x.EndDate) : ordered.ThenBy(x => x.EndDate),
                        _ => ordered
                    };
                }
            }

            return ordered ?? semesters.OrderBy(x => x.SemesterId);
        }

        private SemesterResponse MapToResponse(Semester semester, bool includeCourses = false)
        {
            return new SemesterResponse
            {
                SemesterId = semester.SemesterId,
                SemesterName = semester.SemesterName,
                StartDate = semester.StartDate,
                EndDate = semester.EndDate,
                Courses = includeCourses
                    ? semester.Courses.Select(c => new CourseShortResponse
                    {
                        CourseId = c.CourseId,
                        CourseName = c.CourseName,
                        SubjectCode = c.Subject?.SubjectCode,
                        SubjectName = c.Subject?.SubjectName
                    }).ToList()
                    : null
            };
        }

        private object SelectFields(SemesterResponse semester, string? fields)
        {
            if (string.IsNullOrWhiteSpace(fields))
            {
                return semester;
            }

            var selected = fields.Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim().ToLower())
                .ToList();

            var result = new Dictionary<string, object?>();

            if (selected.Contains("semesterid")) result["semesterId"] = semester.SemesterId;
            if (selected.Contains("semestername")) result["semesterName"] = semester.SemesterName;
            if (selected.Contains("startdate")) result["startDate"] = semester.StartDate;
            if (selected.Contains("enddate")) result["endDate"] = semester.EndDate;

            return result;
        }
    }
}
