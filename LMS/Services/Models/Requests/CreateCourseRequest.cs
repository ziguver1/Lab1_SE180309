using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Models.Requests
{
    public class CreateCourseRequest
    {
        public string CourseName { get; set; } = string.Empty;

        public int SemesterId { get; set; }

        public int SubjectId { get; set; }
    }
}
