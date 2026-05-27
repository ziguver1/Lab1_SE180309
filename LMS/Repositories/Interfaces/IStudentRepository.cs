using Repositories.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.Interfaces
{
    public interface IStudentRepository
    {
        IQueryable<Student> GetAll();

        Task<Student?> GetByIdAsync(int id);

        Task<Student?> GetByIdWithEnrollmentsAsync(int id);

        Task<Student> CreateAsync(Student student);

        Task UpdateAsync(Student student);

        Task DeleteAsync(Student student);
    }
}
