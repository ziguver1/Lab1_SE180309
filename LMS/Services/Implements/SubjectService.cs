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
    public class SubjectService : ISubjectService
    {
        private readonly ISubjectRepository _subjectRepository;

        public SubjectService(ISubjectRepository subjectRepository)
        {
            _subjectRepository = subjectRepository;
        }

        public async Task<PagedResponse<object>> GetAllAsync(QueryParameters query)
        {
            var subjects = _subjectRepository.GetAll();

            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                var keyword = query.Search.ToLower();

                subjects = subjects.Where(x =>
                    x.SubjectCode.ToLower().Contains(keyword) ||
                    x.SubjectName.ToLower().Contains(keyword));
            }

            subjects = ApplySorting(subjects, query.Sort);

            var totalItems = await subjects.CountAsync();

            var page = query.Page <= 0 ? 1 : query.Page;
            var size = query.Size <= 0 ? 10 : query.Size;

            var entities = await subjects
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

        public async Task<SubjectResponse?> GetByIdAsync(int id)
        {
            var subject = await _subjectRepository.GetByIdWithCoursesAsync(id);

            if (subject == null)
            {
                return null;
            }

            return MapToResponse(subject, includeCourses: true);
        }

        public async Task<SubjectResponse> CreateAsync(CreateSubjectRequest request)
        {
            var subject = new Subject
            {
                SubjectCode = request.SubjectCode,
                SubjectName = request.SubjectName,
                Credit = request.Credit
            };

            var created = await _subjectRepository.CreateAsync(subject);

            return MapToResponse(created);
        }

        public async Task<SubjectResponse?> UpdateAsync(int id, UpdateSubjectRequest request)
        {
            var subject = await _subjectRepository.GetByIdAsync(id);

            if (subject == null)
            {
                return null;
            }

            subject.SubjectCode = request.SubjectCode;
            subject.SubjectName = request.SubjectName;
            subject.Credit = request.Credit;

            await _subjectRepository.UpdateAsync(subject);

            return MapToResponse(subject);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var subject = await _subjectRepository.GetByIdAsync(id);

            if (subject == null)
            {
                return false;
            }

            await _subjectRepository.DeleteAsync(subject);
            return true;
        }

        private IQueryable<Subject> ApplySorting(IQueryable<Subject> subjects, string? sort)
        {
            if (string.IsNullOrWhiteSpace(sort))
            {
                return subjects.OrderBy(x => x.SubjectId);
            }

            var fields = sort.Split(',', StringSplitOptions.RemoveEmptyEntries);
            IOrderedQueryable<Subject>? ordered = null;

            foreach (var field in fields)
            {
                var trimmed = field.Trim();
                var desc = trimmed.StartsWith("-");
                var prop = desc ? trimmed[1..].ToLower() : trimmed.ToLower();

                if (ordered == null)
                {
                    ordered = prop switch
                    {
                        "subjectcode" => desc ? subjects.OrderByDescending(x => x.SubjectCode) : subjects.OrderBy(x => x.SubjectCode),
                        "subjectname" => desc ? subjects.OrderByDescending(x => x.SubjectName) : subjects.OrderBy(x => x.SubjectName),
                        "credit" => desc ? subjects.OrderByDescending(x => x.Credit) : subjects.OrderBy(x => x.Credit),
                        _ => subjects.OrderBy(x => x.SubjectId)
                    };
                }
                else
                {
                    ordered = prop switch
                    {
                        "subjectcode" => desc ? ordered.ThenByDescending(x => x.SubjectCode) : ordered.ThenBy(x => x.SubjectCode),
                        "subjectname" => desc ? ordered.ThenByDescending(x => x.SubjectName) : ordered.ThenBy(x => x.SubjectName),
                        "credit" => desc ? ordered.ThenByDescending(x => x.Credit) : ordered.ThenBy(x => x.Credit),
                        _ => ordered
                    };
                }
            }

            return ordered ?? subjects.OrderBy(x => x.SubjectId);
        }

        private SubjectResponse MapToResponse(Subject subject, bool includeCourses = false)
        {
            return new SubjectResponse
            {
                SubjectId = subject.SubjectId,
                SubjectCode = subject.SubjectCode,
                SubjectName = subject.SubjectName,
                Credit = subject.Credit,
                Courses = includeCourses
                    ? subject.Courses.Select(c => new CourseShortResponse
                    {
                        CourseId = c.CourseId,
                        CourseName = c.CourseName,
                        SubjectCode = subject.SubjectCode,
                        SubjectName = subject.SubjectName
                    }).ToList()
                    : null
            };
        }

        private object SelectFields(SubjectResponse subject, string? fields)
        {
            if (string.IsNullOrWhiteSpace(fields))
            {
                return subject;
            }

            var selected = fields.Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim().ToLower())
                .ToList();

            var result = new Dictionary<string, object?>();

            if (selected.Contains("subjectid")) result["subjectId"] = subject.SubjectId;
            if (selected.Contains("subjectcode")) result["subjectCode"] = subject.SubjectCode;
            if (selected.Contains("subjectname")) result["subjectName"] = subject.SubjectName;
            if (selected.Contains("credit")) result["credit"] = subject.Credit;

            return result;
        }
    }
}
