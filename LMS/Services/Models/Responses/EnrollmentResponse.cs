using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Models.Responses
{
    public class EnrollmentResponse
    {
        public int EnrollmentId { get; set; }

        public int StudentId { get; set; }

        public int CourseId { get; set; }

        public DateTime EnrollDate { get; set; }

        public string Status { get; set; } = string.Empty;

        public StudentShortResponse? Student { get; set; }

        public CourseResponse? Course { get; set; }
    }
}
