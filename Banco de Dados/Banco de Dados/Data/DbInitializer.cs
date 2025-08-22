using Banco_de_Dados.Models;

namespace Banco_de_Dados.Data
{
    public class DbInitializer
    {
        public static void Initialize(SchoolContext context)
        {
            context.Database.EnsureCreated();

            // Look for any students.
            if (context.Students.Any())
            {
                return;   // DB has been seeded
            }

            var students = new Student[]
            {
            new Student{FirstName="Carson",LastName="Alexander",ExportElementDate=DateTime.Parse("2005-09-01")},
            new Student{FirstName="Meredith",LastName="Alonso",ExportElementDate=DateTime.Parse("2002-09-01")},
            new Student{FirstName="Arturo",LastName="Anand",ExportElementDate=DateTime.Parse("2003-09-01")},
            new Student{FirstName="Gytis",LastName="Barzdukas",ExportElementDate=DateTime.Parse("2002-09-01")},
            new Student{FirstName="Yan",LastName="Li",ExportElementDate=DateTime.Parse("2002-09-01")},
            new Student{FirstName="Peggy",LastName="Justice",ExportElementDate=DateTime.Parse("2001-09-01")},
            new Student{FirstName="Laura",LastName="Norman",ExportElementDate=DateTime.Parse("2003-09-01")},
            new Student{FirstName="Nino",LastName="Olivetto",ExportElementDate=DateTime.Parse("2005-09-01")}
            };
            foreach (Student s in students)
            {
                context.Students.Add(s);
            }
            context.SaveChanges();


        }

    }
}
