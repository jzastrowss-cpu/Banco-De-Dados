using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Banco_de_Dados.Models
{
    [PrimaryKey(nameof(StudentID), nameof(CourseID))]
    public class StudentCourses
    {
        //Student
        public int StudentID { get; set; }
        [ForeignKey(nameof(StudentID))]
        public Student? Student { get; set; }//Property Navigation (Propriedade de navegação)

        //Course
        public int CourseID { get; set; }
        [ForeignKey(nameof(CourseID))]
        public Course? Course { get; set; }//Property Navigation (Propriedade de navegação)
    }
}
