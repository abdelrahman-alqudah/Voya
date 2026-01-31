using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FirstRESTProject.Controllers
{
    [Route("api/MyFirstAPI")]
    [ApiController]
    public class MyFirstAPIController : ControllerBase
    {
        
        [HttpGet("YourName", Name = "YourName")]
        public string GetMyName()
        {
            return "My name is Abed Elrahman AL-Qudah";
        }

        [HttpGet("MyName", Name = "MyName")]
        public string GetYourName()
        {
            return "My name is Saif";
        }
        // here if i let it like [HttpGet] and the first one the same it will cause ambiguas error because it wont know which one to do method get for it 
        [HttpGet("sum/{n1}/{n2}")]
        public int Sum2Numbers(int n1, int n2)
        {
            return n1 + n2;
        }

        [HttpGet("Multiply/{n1}/{n2}")]
        public int Multiply2Numbers(int n1, int n2)
        {
            return n1 * n2;
        }
    }
}