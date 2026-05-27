using Repositories.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.Interfaces
{
    public interface ISemesterRepository
    {
        IQueryable<Semester> GetAll();

        Task<Semester?> GetByIdAsync(int id);

        Task<Semester?> GetByIdWithCoursesAsync(int id);

        Task<Semester> CreateAsync(Semester semester);

        Task UpdateAsync(Semester semester);

        Task DeleteAsync(Semester semester);
    }
}
