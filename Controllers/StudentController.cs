using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.SqlServer.Query.Internal;
using Repository_Pattern_School.Model;
using Repository_Pattern_School.Repository;

namespace Repository_Pattern_School.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly IStudent _studentRepository;

        public StudentController(IStudent studentRepository)
        {
            _studentRepository = studentRepository;
        }

        [HttpPost]
        public async Task<ActionResult<StudentModel>> CreateStudent(StudentModel student)
        {
            var createdStudent = await _studentRepository.AddNewStudent(student);
            return createdStudent;
        }
    }
}
