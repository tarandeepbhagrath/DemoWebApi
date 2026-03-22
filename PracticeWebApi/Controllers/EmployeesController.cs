using Microsoft.AspNetCore.Mvc;
using PracticeWebApi.Services;

namespace PracticeWebApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class EmployeesController : Controller
    {
        [HttpGet("GetEmployee")]
        public string[] Index()
        {
            DBConnection dBConnection = new DBConnection();
            dBConnection.GetEmployee();

            return new[] { "Taran", "Aman" } ;
        }
    }
}
