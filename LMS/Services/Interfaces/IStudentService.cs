using Services.Models.Requests;
using Services.Models.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Interfaces
{
    public interface IStudentService
    {
        Task<PagedResponse<object>> GetAllAsync(QueryParameters query);

        Task<StudentResponse?> GetByIdAsync(int id);

        Task<StudentResponse> CreateAsync(CreateStudentRequest request);

        Task<StudentResponse?> UpdateAsync(int id, UpdateStudentRequest request);

        Task<bool> DeleteAsync(int id);
    }
}
