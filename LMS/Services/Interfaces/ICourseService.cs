using Services.Models.Requests;
using Services.Models.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Interfaces
{
    public interface ICourseService
    {
        Task<PagedResponse<object>> GetAllAsync(QueryParameters query);

        Task<CourseResponse?> GetByIdAsync(int id);

        Task<CourseResponse> CreateAsync(CreateCourseRequest request);

        Task<CourseResponse?> UpdateAsync(int id, UpdateCourseRequest request);

        Task<bool> DeleteAsync(int id);
    }
}
