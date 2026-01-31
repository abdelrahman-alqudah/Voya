using Microsoft.AspNetCore.Mvc;
using student.DatasSimulation;
using student.Model;

namespace student.Controllers
{
    [ApiController]
    [Route("api/Students")]
    public class HomeController : Controller
    {

        [HttpGet("GetAllStudents", Name = "GetAllStudents")]
        public ActionResult<IEnumerable<Student>> GetAllStudents()
        {
            return Ok(studentDataSimulation.studentList);
        }

        [HttpGet("GetPassedStudents", Name = "GetPassedStudents")]
        public ActionResult<IEnumerable<Student>> GetPassedStudents()
        {
            var passsedStudent = studentDataSimulation.studentList.Where(Student => Student.Grade >= 50);
            return Ok(passsedStudent);
        }

        [HttpGet("GetAvg", Name = "GetAvg")]
        public ActionResult<IEnumerable<Student>> GetAvg()
        {
            var Avg = studentDataSimulation.studentList.Average(Student => Student.Grade);
            return Ok(Avg);
        }


        [HttpGet("{ID}", Name = "GetStudentByID")]
        public ActionResult<Student> GetStudentByID(int ID)
        {
            var student = studentDataSimulation.studentList.FirstOrDefault(s => s.ID == ID);

            if (student == null)
            {
                return NotFound();
            }

            return Ok(student);
        }

        [HttpPost(Name = "AddStudent")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]

        public ActionResult<Student> AddStudent(Student newStudent)
        {
            if(newStudent==null||string.IsNullOrEmpty(newStudent.Name)||newStudent.Age<0||newStudent.Grade < 0)
            {
                return BadRequest("Invalid Request data");

            }
            newStudent.ID = studentDataSimulation.studentList.Count > 0 ? studentDataSimulation.studentList.Max(s => s.ID) + 1 : 1;
            studentDataSimulation.studentList.Add(newStudent);
            return CreatedAtRoute("GetStudentByID", new { ID = newStudent.ID }, newStudent);
        }

    }
}

    