using System;
using System.Net.Http;
using System.Net.Http.Json;

namespace StudentApiClient
{
    class Program
    {
        static readonly HttpClient httpClient = new HttpClient();


        static async Task Main(string[] args)
        {
            httpClient.BaseAddress = new Uri("https://localhost:7141/api/Students/");
            await GetAllStudents();

            await GetPassedStudents();

            await GetAvg();

            await GetStudentById(1); // Example: Get student with ID 1
            await GetStudentById(4); 

            var newStudent = new Students { Name = "Mazen Abdullah", Age = 20, Grade = 85 };
            await AddStudent(newStudent); // Example: Add a new student

            await GetAllStudents();


        }

        static async Task GetAllStudents()
        {
            try
            {
                Console.WriteLine("\n--------------------------------------");
                Console.WriteLine("\n Fetching all Students");
                var Students = await httpClient.GetFromJsonAsync<List<Students>>("GetAllStudents");
                if (Students != null)
                {
                    foreach (var student in Students)
                    {
                        Console.WriteLine($" ID: {student.ID} , Name: {student.Name}, Age : {student.Age}, Grade: {student.Grade}");
                    }

                }

            }
            catch (Exception ex)
            {
                Console.WriteLine($" an erorr occured {ex.Message}");

            }

        }

        static async Task GetPassedStudents()
        {
            try
            {
                Console.WriteLine("\n--------------------------------------");
                Console.WriteLine("\n Fetching all Students");
                var Students = await httpClient.GetFromJsonAsync<List<Students>>("GetPassedStudents");
                if (Students != null)
                {
                    foreach (var student in Students)
                    {
                        Console.WriteLine($" ID: {student.ID} , Name: {student.Name}, Age : {student.Age}, Grade: {student.Grade}");
                    }

                }

            }
            catch (Exception ex)
            {
                Console.WriteLine($" an erorr occured {ex.Message}");

            }

        }

        static async Task GetAvg()
        {
            try
            {
                var Avg = await httpClient.GetFromJsonAsync<float>("GetAvg");

                Console.WriteLine("\n getting AVG");
                Console.WriteLine($"Avg: {Avg}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"error occured {ex.Message}");
            }
        }

        static async Task AddStudent(Students newStudent)
        {
            try
            {
                Console.WriteLine("\n_____________________________");
                Console.WriteLine("\nAdding a new student...\n");

                var response = await httpClient.PostAsJsonAsync("", newStudent);

                if (response.IsSuccessStatusCode)
                {
                    var addedStudent = await response.Content.ReadFromJsonAsync<Students>();
                    Console.WriteLine($"Added Student - ID: {addedStudent.ID}, Name: {addedStudent.Name}, Age: {addedStudent.Age}, Grade: {addedStudent.Grade}");
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
                {
                    Console.WriteLine("Bad Request: Invalid student data.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
            }
        }

        static async Task GetStudentById(int id)
        {
            try
            {
                Console.WriteLine("\n_____________________________");
                Console.WriteLine($"\nFetching student with ID {id}...\n");

                var response = await httpClient.GetAsync($"{id}");

                if (response.IsSuccessStatusCode)
                {
                    var student = await response.Content.ReadFromJsonAsync<Students>();
                    if (student != null)
                    {
                        Console.WriteLine($"ID: {student.ID}, Name: {student.Name}, Age: {student.Age}, Grade: {student.Grade}");
                    }
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
                {
                    Console.WriteLine($"Bad Request: Not accepted ID {id}");
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    Console.WriteLine($"Not Found: Student with ID {id} not found.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
            }
        }



        class Students
        {

            public int ID { get; set; }
            public string? Name { get; set; }

            public int Age { get; set; }
            public int Grade { get; set; }

        }

    }
}