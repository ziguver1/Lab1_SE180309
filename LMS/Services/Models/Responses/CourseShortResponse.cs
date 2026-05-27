using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Models.Responses
{
    public class CourseShortResponse
    {
        public int CourseId { get; set; }

        public string CourseName { get; set; } = string.Empty;

        public string? SubjectCode { get; set; }

        public string? SubjectName { get; set; }
    }
}
