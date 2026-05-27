using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Repositories.Entities;

namespace Repositories.Interfaces
{
    public interface IEnrollmentRepository
    {
        IQueryable<Enrollment> GetAll();

        Task<Enrollment?> GetByIdAsync(int id);

        Task<Enrollment?> GetByIdWithDetailsAsync(int id);

        Task<Enrollment> CreateAsync(Enrollment enrollment);

        Task UpdateAsync(Enrollment enrollment);

        Task DeleteAsync(Enrollment enrollment);
    }
}
