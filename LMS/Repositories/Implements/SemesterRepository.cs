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
    public class SemesterRepository : ISemesterRepository
    {
        private readonly LmsDbContext _context;

        public SemesterRepository(LmsDbContext context)
        {
            _context = context;
        }

        public IQueryable<Semester> GetAll()
        {
            return _context.Semesters.AsQueryable();
        }

        public async Task<Semester?> GetByIdAsync(int id)
        {
            return await _context.Semesters
                .FirstOrDefaultAsync(x => x.SemesterId == id);
        }

        public async Task<Semester?> GetByIdWithCoursesAsync(int id)
        {
            return await _context.Semesters
                .Include(x => x.Courses)
                    .ThenInclude(x => x.Subject)
                .FirstOrDefaultAsync(x => x.SemesterId == id);
        }

        public async Task<Semester> CreateAsync(Semester semester)
        {
            _context.Semesters.Add(semester);
            await _context.SaveChangesAsync();
            return semester;
        }

        public async Task UpdateAsync(Semester semester)
        {
            _context.Semesters.Update(semester);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Semester semester)
        {
            _context.Semesters.Remove(semester);
            await _context.SaveChangesAsync();
        }
    }
}
