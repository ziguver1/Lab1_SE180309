using PRN232.LMS.Repositories.Data;
using Repositories.Entities;
using Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Repositories.Implements
{
    public class EnrollmentRepository : IEnrollmentRepository
    {
        private readonly LmsDbContext _context;

        public EnrollmentRepository(LmsDbContext context)
        {
            _context = context;
        }

        public IQueryable<Enrollment> GetAll()
        {
            return _context.Enrollments
                .Include(x => x.Student)
                .Include(x => x.Course)
                    .ThenInclude(x => x.Subject)
                .Include(x => x.Course)
                    .ThenInclude(x => x.Semester)
                .AsQueryable();
        }

        public async Task<Enrollment?> GetByIdAsync(int id)
        {
            return await _context.Enrollments
                .FirstOrDefaultAsync(x => x.EnrollmentId == id);
        }

        public async Task<Enrollment?> GetByIdWithDetailsAsync(int id)
        {
            return await _context.Enrollments
                .Include(x => x.Student)
                .Include(x => x.Course)
                    .ThenInclude(x => x.Subject)
                .Include(x => x.Course)
                    .ThenInclude(x => x.Semester)
                .FirstOrDefaultAsync(x => x.EnrollmentId == id);
        }

        public async Task<Enrollment> CreateAsync(Enrollment enrollment)
        {
            _context.Enrollments.Add(enrollment);
            await _context.SaveChangesAsync();
            return enrollment;
        }

        public async Task UpdateAsync(Enrollment enrollment)
        {
            _context.Enrollments.Update(enrollment);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Enrollment enrollment)
        {
            _context.Enrollments.Remove(enrollment);
            await _context.SaveChangesAsync();
        }
    }
}
