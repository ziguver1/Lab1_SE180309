using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Services.Models.Requests;
using Services.Models.Responses;

namespace Services.Interfaces
{
    public interface ISemesterService
    {
        Task<PagedResponse<object>> GetAllAsync(QueryParameters query);

        Task<SemesterResponse?> GetByIdAsync(int id);

        Task<SemesterResponse> CreateAsync(CreateSemesterRequest request);

        Task<SemesterResponse?> UpdateAsync(int id, UpdateSemesterRequest request);

        Task<bool> DeleteAsync(int id);
    }
}
