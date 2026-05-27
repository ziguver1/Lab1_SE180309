namespace Services.Models.Responses
{
    public class EnrollmentShortResponse
    {
        public int EnrollmentId { get; set; }

        public string Status { get; set; } = string.Empty;

        public DateTime EnrollDate { get; set; }

        public int CourseId { get; set; }

        public string CourseName { get; set; } = string.Empty;

        public string SubjectCode { get; set; } = string.Empty;
    }
}
