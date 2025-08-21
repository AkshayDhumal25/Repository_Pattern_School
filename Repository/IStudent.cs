using Repository_Pattern_School.Model;

namespace Repository_Pattern_School.Repository
{
    public interface IStudent
    {
        Task<StudentModel> AddNewStudent(StudentModel student);
        Task<IEnumerable<StudentModel>> GetAllStudents();
        Task<StudentModel?> GetStudentById(int id);
    }
}
