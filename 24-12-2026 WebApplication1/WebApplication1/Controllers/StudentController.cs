using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class StudentController : Controller
    {
        //public IActionResult Index()
        //{
        //    return View();
        //}
        //public IActionResult Index()
        //{
        //    return Content("This is an Index page");
        //}
        //public String firstname()
        //{
        //    return "This is a firstname page";
        //}

        //public string lastname()
        //{
        //    return "This is a lastname page";
        //}
        //public IActionResult FirstName()
        //{
        //    return View();
        //}
        //public IActionResult LastName()
        //{
        //    return View();
        //}

        //public IActionResult Index()
        //{
        //    ViewData["Name"] = "Rahul";
        //    ViewData["Age"] = 22;
        //    ViewData["Course"] = "Computer Science";
        //    ViewData["Marks"] = 85;
        //    return View();
        //}
        //public IActionResult Index()
        //{
        //    List<string> students = new List<string>()
        //    {
        //        "Rahul",
        //        "Ramesh",
        //        "Suresh",
        //        "Mahesh"
        //    };
        //    ViewData["Students"] = students;
        //    return View();  
        //}
        //public IActionResult Index()
        //{
        //    ViewBag.Name = "Rahul";
        //    ViewBag.Age = 22;
        //    ViewBag.Course = "Computer Science";
        //    ViewBag.Marks = 85;
        //    return View();
        //}

        //public IActionResult Index()
        //{
        //    List<string> students = new List<string>()
        //    {
        //        "Rahul",
        //        "Ramesh",
        //        "Suresh",
        //        "Mahesh"
        //    };
        //    ViewBag.students = students;
        //    return View();
        //}
        //public IActionResult Index()
        //{
        //    ViewData["Name"] = "Rahul";
        //    ViewBag.Course = "C#";
        //    TempData["Message"]= "Student registered successfully";
        //    return RedirectToAction("Details");
        //}

        //public IActionResult Details()
        //{
        //    return View();
        //}
        public IActionResult Index()
        {
            Student student = new Student
            {
                Id = 1,
                Name = "Rahul",
                Course = "C#",
                Marks = 85
            };
            return View(student);
        }
    }
}
