using Services.Models.Requests;
using Services.Models.Responses;
using Repositories.Entities;
using Repositories.Interfaces;
using Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Services.Implements
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _studentRepository;

        public StudentService(IStudentRepository studentRepository)
        {
            _studentRepository = studentRepository;
        }

        public async Task<PagedResponse<object>> GetAllAsync(QueryParameters query)
        {
            var students = _studentRepository.GetAll();

            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                var keyword = query.Search.ToLower();

                students = students.Where(x =>
                    x.FullName.ToLower().Contains(keyword) ||
                    x.Email.ToLower().Contains(keyword));
            }

            if (!string.IsNullOrWhiteSpace(query.Sort))
            {
                students = ApplySorting(students, query.Sort);
            }
            else
            {
                students = students.OrderBy(x => x.StudentId);
            }

            var totalItems = await students.CountAsync();

            var page = query.Page <= 0 ? 1 : query.Page;
            var size = query.Size <= 0 ? 10 : query.Size;

            var entities = await students
                .Skip((page - 1) * size)
                .Take(size)
                .ToListAsync();

            var responses = entities.Select(x => new StudentResponse
            {
                StudentId = x.StudentId,
                FullName = x.FullName,
                Email = x.Email,
                DateOfBirth = x.DateOfBirth
            }).ToList();

            var selectedItems = responses
                .Select(x => SelectStudentFields(x, query.Fields))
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

        public async Task<StudentResponse?> GetByIdAsync(int id)
        {
            var student = await _studentRepository.GetByIdWithEnrollmentsAsync(id);

            if (student == null)
            {
                return null;
            }

            return new StudentResponse
            {
                StudentId = student.StudentId,
                FullName = student.FullName,
                Email = student.Email,
                DateOfBirth = student.DateOfBirth,
                Enrollments = student.Enrollments.Select(e => new EnrollmentShortResponse
                {
                    EnrollmentId = e.EnrollmentId,
                    Status = e.Status,
                    EnrollDate = e.EnrollDate,
                    CourseId = e.CourseId,
                    CourseName = e.Course.CourseName,
                    SubjectCode = e.Course.Subject.SubjectCode
                }).ToList()
            };
        }

        public async Task<StudentResponse> CreateAsync(CreateStudentRequest request)
        {
            var student = new Student
            {
                FullName = request.FullName,
                Email = request.Email,
                DateOfBirth = request.DateOfBirth
            };

            var created = await _studentRepository.CreateAsync(student);

            return new StudentResponse
            {
                StudentId = created.StudentId,
                FullName = created.FullName,
                Email = created.Email,
                DateOfBirth = created.DateOfBirth
            };
        }

        public async Task<StudentResponse?> UpdateAsync(int id, UpdateStudentRequest request)
        {
            var student = await _studentRepository.GetByIdAsync(id);

            if (student == null)
            {
                return null;
            }

            student.FullName = request.FullName;
            student.Email = request.Email;
            student.DateOfBirth = request.DateOfBirth;

            await _studentRepository.UpdateAsync(student);

            return new StudentResponse
            {
                StudentId = student.StudentId,
                FullName = student.FullName,
                Email = student.Email,
                DateOfBirth = student.DateOfBirth
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var student = await _studentRepository.GetByIdAsync(id);

            if (student == null)
            {
                return false;
            }

            await _studentRepository.DeleteAsync(student);
            return true;
        }

        private IQueryable<Student> ApplySorting(IQueryable<Student> students, string sort)
        {
            var fields = sort.Split(',', StringSplitOptions.RemoveEmptyEntries);

            IOrderedQueryable<Student>? orderedStudents = null;

            foreach (var field in fields)
            {
                var trimmed = field.Trim();
                var isDescending = trimmed.StartsWith("-");
                var property = isDescending ? trimmed.Substring(1) : trimmed;

                if (orderedStudents == null)
                {
                    orderedStudents = property.ToLower() switch
                    {
                        "fullname" => isDescending
                            ? students.OrderByDescending(x => x.FullName)
                            : students.OrderBy(x => x.FullName),

                        "email" => isDescending
                            ? students.OrderByDescending(x => x.Email)
                            : students.OrderBy(x => x.Email),

                        "dateofbirth" => isDescending
                            ? students.OrderByDescending(x => x.DateOfBirth)
                            : students.OrderBy(x => x.DateOfBirth),

                        _ => students.OrderBy(x => x.StudentId)
                    };
                }
                else
                {
                    orderedStudents = property.ToLower() switch
                    {
                        "fullname" => isDescending
                            ? orderedStudents.ThenByDescending(x => x.FullName)
                            : orderedStudents.ThenBy(x => x.FullName),

                        "email" => isDescending
                            ? orderedStudents.ThenByDescending(x => x.Email)
                            : orderedStudents.ThenBy(x => x.Email),

                        "dateofbirth" => isDescending
                            ? orderedStudents.ThenByDescending(x => x.DateOfBirth)
                            : orderedStudents.ThenBy(x => x.DateOfBirth),

                        _ => orderedStudents
                    };
                }
            }

            return orderedStudents ?? students.OrderBy(x => x.StudentId);
        }

        private object SelectStudentFields(StudentResponse student, string? fields)
        {
            if (string.IsNullOrWhiteSpace(fields))
            {
                return student;
            }

            var selectedFields = fields
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim().ToLower())
                .ToList();

            var result = new Dictionary<string, object?>();

            if (selectedFields.Contains("studentid"))
                result["studentId"] = student.StudentId;

            if (selectedFields.Contains("fullname"))
                result["fullName"] = student.FullName;

            if (selectedFields.Contains("email"))
                result["email"] = student.Email;

            if (selectedFields.Contains("dateofbirth"))
                result["dateOfBirth"] = student.DateOfBirth;

            return result;
        }

    }
}
