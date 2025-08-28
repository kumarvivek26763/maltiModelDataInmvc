using System.Diagnostics;
using maltiModelData.Models;
using Microsoft.AspNetCore.Mvc;

namespace maltiModelData.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }
        public IActionResult showStudentList()
        {
            List<Student> students = new List<Student>()
            {
                new Student() {RollNO = 1,Name="vivek Gupta", Age=19, Gender="male", Course="java" },
                new Student() {RollNO = 2,Name="vinay Gupta", Age=15, Gender="male", Course="java scripts" },
                new Student() {RollNO = 3,Name="Sanddep kumar", Age=23, Gender="male", Course="c#" },
                new Student() {RollNO = 4,Name="Shivek Gupta", Age=20, Gender="male", Course="c" },
                new Student() {RollNO = 5,Name="Sujit kumar", Age=25, Gender="male", Course="Python" },
                new Student() {RollNO = 6,Name="Ajit kumar", Age=19, Gender="male", Course="C++" }


            };
            return View(students);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
