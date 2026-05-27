using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Models.Responses
{
    public class CourseResponse
    {
        public int CourseId { get; set; }

        public string CourseName { get; set; } = string.Empty;

        public int SemesterId { get; set; }

        public string? SemesterName { get; set; }

        public int SubjectId { get; set; }

        public string? SubjectCode { get; set; }

        public string? SubjectName { get; set; }

        public List<EnrollmentShortResponse>? Enrollments { get; set; }
    }
}
