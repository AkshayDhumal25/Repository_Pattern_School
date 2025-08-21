using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;

namespace Repository_Pattern_School.Model
{
    public class StudentModel
    {
        [Key]
        public int RollNo { get; set; }

        public string Name { get; set; }

        public string Gender { get; set; }

        public int Standard { get; set; }
    }
}
