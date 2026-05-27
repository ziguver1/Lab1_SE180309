using Microsoft.EntityFrameworkCore;
using PRN232.LMS.Repositories.Data;
using Repositories.Entities;
using Repositories.Interfaces;

namespace Repositories.Implements;

public class StudentRepository : IStudentRepository
{
    private readonly LmsDbContext _context;

    public StudentRepository(LmsDbContext context)
    {
        _context = context;
    }

    public IQueryable<Student> GetAll()
    {
        return _context.Students.AsQueryable();
    }

    public async Task<Student?> GetByIdAsync(int id)
    {
        return await _context.Students
            .FirstOrDefaultAsync(x => x.StudentId == id);
    }

    public async Task<Student?> GetByIdWithEnrollmentsAsync(int id)
    {
        return await _context.Students
            .Include(x => x.Enrollments)
                .ThenInclude(x => x.Course)
                    .ThenInclude(x => x.Subject)
            .FirstOrDefaultAsync(x => x.StudentId == id);
    }

    public async Task<Student> CreateAsync(Student student)
    {
        _context.Students.Add(student);
        await _context.SaveChangesAsync();
        return student;
    }

    public async Task UpdateAsync(Student student)
    {
        _context.Students.Update(student);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Student student)
    {
        _context.Students.Remove(student);
        await _context.SaveChangesAsync();
    }
}