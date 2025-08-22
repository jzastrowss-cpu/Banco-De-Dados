using System.ComponentModel.DataAnnotations;

namespace Banco_de_Dados.Models
{
    public class Student
    {
        [Key]
        public int ID { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public DateTime ExportElementDate { get; set; }
        public List<StudentCourses>? StudentCourses { get; set; }//Property Navigation (Propriedade de navegação)
    }
}
