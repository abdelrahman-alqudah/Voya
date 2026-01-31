using EmployeesAPI.Model;
namespace EmployeesAPI.Data
{
    public class AppDbContext
    {
        public static readonly List<Employees> EmployeesList = new List<Employees>()
        {
            new Employees()  { ID = 1, FirstName = "AbdElrahman", MiddleName = "Munther" ,Position = "Project Manager",Salary = 6000},
            new Employees() {ID =2 , FirstName = "Feras", MiddleName = "Bassam",Position = "Team Leader", Salary = 5000},
            new Employees() {ID =3 , FirstName = "Fares", MiddleName = "Bassam",Position = "UI/UX designer", Salary = 4000},
            new Employees() {ID =4 , FirstName = "Saif", MiddleName = "Husam",Position = "SOC", Salary = 4000}


        };
    }
}


