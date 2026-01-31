using student.Model;
namespace student.DatasSimulation
{
    public class studentDataSimulation
    {
        public static readonly List<Student> studentList = new List<Student>()
        {
            new Student() {ID = 1 , Name = "Khalid Omar",Age = 19,Grade = 98 },
            new Student() {ID = 2 , Name = "Ahmad Mansi",Age = 29,Grade = 28 },
            new Student() {ID = 3 , Name = "Feras Alnajjar",Age = 25,Grade = 100 },
            new Student() {ID = 4 , Name = "Abdalrahman Alqudah",Age = 19,Grade = 100 }

        };
    }
}
