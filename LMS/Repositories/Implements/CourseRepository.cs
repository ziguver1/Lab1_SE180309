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
    public class CourseRepository : ICourseRepository
    {
        private readonly LmsDbContext _context;

        public CourseRepository(LmsDbContext context)
        {
            _context = context;
        }

        public IQueryable<Course> GetAll()
        {
            return _context.Courses
                .Include(x => x.Semester)
                .Include(x => x.Subject)
                .AsQueryable();
        }

        public async Task<Course?> GetByIdAsync(int id)
        {
            return await _context.Courses
                .FirstOrDefaultAsync(x => x.CourseId == id);
        }

        public async Task<Course?> GetByIdWithDetailsAsync(int id)
        {
            return await _context.Courses
                .Include(x => x.Semester)
                .Include(x => x.Subject)
                .Include(x => x.Enrollments)
                    .ThenInclude(x => x.Student)
                .FirstOrDefaultAsync(x => x.CourseId == id);
        }

        public async Task<Course> CreateAsync(Course course)
        {
            _context.Courses.Add(course);
            await _context.SaveChangesAsync();
            return course;
        }

        public async Task UpdateAsync(Course course)
        {
            _context.Courses.Update(course);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Course course)
        {
            _context.Courses.Remove(course);
            await _context.SaveChangesAsync();
        }
    }
}
