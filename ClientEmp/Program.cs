using System;
using System.Globalization;
using System.Net.Http;
using System.Net.Http.Json;
class Program
{
    static readonly HttpClient HttpClient = new HttpClient();
    static async Task Main(string[] args)
    {
        HttpClient.BaseAddress = new Uri("https://localhost:7274/api/Employees/");
            await GetAllEmp();

    }
    public static async Task GetAllEmp()
    {
        try
        {
            var Employees = await HttpClient.GetFromJsonAsync<List<Employees>>("GetAllEmployees");
            if (Employees != null)
            {
                foreach (var Employee in Employees)
                {
                    Console.WriteLine($"The Name Of Emp:{Employee.FirstName},middle name:{Employee.MiddleName} , Position:{Employee.Position}, Salary:{Employee.Salary} ");
                }
            }

        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erorr Ouccured {ex.Message}");
        }

    }
    class Employees
    {
        public int ID { get; set; }
        public string? FirstName { get; set; }

        public string? MiddleName { get; set; }


        public string? Position { get; set; }

        public int Salary { get; set; }



    }
}