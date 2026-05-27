using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Services.Models.Requests;
using Services.Models.Responses;

namespace Services.Interfaces
{
    public interface IEnrollmentService
    {
        Task<PagedResponse<object>> GetAllAsync(QueryParameters query);

        Task<EnrollmentResponse?> GetByIdAsync(int id);

        Task<EnrollmentResponse> CreateAsync(CreateEnrollmentRequest request);

        Task<EnrollmentResponse?> UpdateAsync(int id, UpdateEnrollmentRequest request);

        Task<bool> DeleteAsync(int id);

        Task<PagedResponse<object>?> GetEnrollmentsByCourseIdAsync(int courseId, QueryParameters query);
    }
}
