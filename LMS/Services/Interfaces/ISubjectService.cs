using Services.Models.Requests;
using Services.Models.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Interfaces
{
    public interface ISubjectService
    {
        Task<PagedResponse<object>> GetAllAsync(QueryParameters query);

        Task<SubjectResponse?> GetByIdAsync(int id);

        Task<SubjectResponse> CreateAsync(CreateSubjectRequest request);

        Task<SubjectResponse?> UpdateAsync(int id, UpdateSubjectRequest request);

        Task<bool> DeleteAsync(int id);
    }
}
