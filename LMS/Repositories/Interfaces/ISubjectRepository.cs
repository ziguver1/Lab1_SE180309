using Repositories.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.Interfaces
{
    public interface ISubjectRepository
    {
        IQueryable<Subject> GetAll();

        Task<Subject?> GetByIdAsync(int id);

        Task<Subject?> GetByIdWithCoursesAsync(int id);

        Task<Subject> CreateAsync(Subject subject);

        Task UpdateAsync(Subject subject);

        Task DeleteAsync(Subject subject);
    }
}
