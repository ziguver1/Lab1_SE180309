using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Models.Responses
{
    public class SemesterResponse
    {
        public int SemesterId { get; set; }

        public string SemesterName { get; set; } = string.Empty;

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public List<CourseShortResponse>? Courses { get; set; }
    }
}
