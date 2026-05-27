using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Repositories.Entities;
namespace Repositories.Interfaces
{
    public interface ICourseRepository
    {
        IQueryable<Course> GetAll();

        Task<Course?> GetByIdAsync(int id);

        Task<Course?> GetByIdWithDetailsAsync(int id);

        Task<Course> CreateAsync(Course course);

        Task UpdateAsync(Course course);

        Task DeleteAsync(Course course);
    }
}
