using Microsoft.EntityFrameworkCore;
using Repository_Pattern_School.Data;
using Repository_Pattern_School.Model;

namespace Repository_Pattern_School.Repository
{
    public class StudentRepository : IStudent
    {
        private readonly AppDbContext _context;

        public StudentRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<StudentModel> AddNewStudent(StudentModel student)
        {
            _context.students.Add(student);
            await _context.SaveChangesAsync();
            return student;
        }

        public async Task<IEnumerable<StudentModel>> GetAllStudents()
        {
            return await _context.students.ToListAsync();
        }

        public async Task<StudentModel?> GetStudentById(int id)
        {
            return await _context.students.FindAsync(id);
        }
    }
}
