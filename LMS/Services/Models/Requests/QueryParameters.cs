using System.ComponentModel;

namespace Services.Models.Requests
{
    public class QueryParameters
    {
        /// <summary>
        /// Keyword to search/filter the data (e.g. search by name, email, code, status).
        /// </summary>
        public string? Search { get; set; }

        /// <summary>
        /// Fields to sort by. Use '-' prefix for descending. Separate multiple fields with comma (e.g. "fullName", "-dateOfBirth").
        /// </summary>
        public string? Sort { get; set; }

        /// <summary>
        /// The current page number (starts at 1).
        /// </summary>
        [DefaultValue(1)]
        public int Page { get; set; } = 1;

        /// <summary>
        /// The number of items to return per page.
        /// </summary>
        [DefaultValue(10)]
        public int Size { get; set; } = 10;

        /// <summary>
        /// Comma-separated list of specific fields to select/return (e.g. "studentId,fullName,email").
        /// </summary>
        public string? Fields { get; set; }

        /// <summary>
        /// Comma-separated list of related resources to expand/include in the response (e.g. "student,course").
        /// </summary>
        public string? Expand { get; set; }
    }
}
