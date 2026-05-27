using Microsoft.EntityFrameworkCore;
using PRN232.LMS.Repositories.Data;
using Repositories.Entities;
using Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Repositories.Implements
{
    public class SubjectRepository : ISubjectRepository
    {
        private readonly LmsDbContext _context;

        public SubjectRepository(LmsDbContext context)
        {
            _context = context;
        }

        public IQueryable<Subject> GetAll()
        {
            return _context.Subjects.AsQueryable();
        }

        public async Task<Subject?> GetByIdAsync(int id)
        {
            return await _context.Subjects
                .FirstOrDefaultAsync(x => x.SubjectId == id);
        }

        public async Task<Subject?> GetByIdWithCoursesAsync(int id)
        {
            return await _context.Subjects
                .Include(x => x.Courses)
                .FirstOrDefaultAsync(x => x.SubjectId == id);
        }

        public async Task<Subject> CreateAsync(Subject subject)
        {
            _context.Subjects.Add(subject);
            await _context.SaveChangesAsync();
            return subject;
        }

        public async Task UpdateAsync(Subject subject)
        {
            _context.Subjects.Update(subject);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Subject subject)
        {
            _context.Subjects.Remove(subject);
            await _context.SaveChangesAsync();
        }
    }
}
